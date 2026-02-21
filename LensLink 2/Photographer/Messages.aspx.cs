using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LensLink_2.Photographer
{
    public partial class Messages : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;
        private int currentUserId;
        private string userRole;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/User/Index.aspx");
                return;
            }

            currentUserId = Convert.ToInt32(Session["UserID"]);
            userRole = Session["UserRole"]?.ToString() ?? "Photographer";

            // Verify user is a photographer
            if (userRole != "Photographer")
            {
                Response.Redirect("~/User/Index.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadConversations();

                // Check if we're coming from a direct link with conversationId
                string conversationIdParam = Request.QueryString["conversationId"];
                if (!string.IsNullOrEmpty(conversationIdParam) && int.TryParse(conversationIdParam, out int conversationId))
                {
                    // Verify the conversation exists and user has access to it
                    if (VerifyConversationAccess(conversationId))
                    {
                        LoadMessages(conversationId);

                        // Add JavaScript to select the conversation in the UI
                        ClientScript.RegisterStartupScript(this.GetType(), "SelectConversation",
                            $"currentConversationId = {conversationId}; " +
                            $"document.getElementById('{hdnCurrentConversation.ClientID}').value = {conversationId}; " +
                            "setTimeout(function() { " +
                            $"var activeItem = document.querySelector('[data-conversation-id=\"{conversationId}\"]'); " +
                            "if (activeItem) { activeItem.classList.add('active'); " +
                            "var participantName = activeItem.querySelector('.conversation-name span').textContent; " +
                            "document.getElementById('chatParticipantName').textContent = participantName; } }, 100);", true);
                    }
                }
            }
            else
            {
                // Handle conversation selection
                if (Request.Form["__EVENTTARGET"] == hdnCurrentConversation.UniqueID)
                {
                    int conversationId = Convert.ToInt32(hdnCurrentConversation.Value);
                    LoadMessages(conversationId);
                }
            }
        }

        private bool VerifyConversationAccess(int conversationId)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM Conversations 
                WHERE ConversationID = @ConversationID 
                  AND (ParticipantOneID = @CurrentUserId OR ParticipantTwoID = @CurrentUserId)
                  AND IsActive = 1";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                    cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        private void LoadConversations()
        {
            try
            {
                string query = @"
                ;WITH LastMessages AS (
                    SELECT 
                        m.ConversationID,
                        CAST(m.MessageContent AS NVARCHAR(MAX)) AS MessageContent,
                        m.SentAt,
                        ROW_NUMBER() OVER (PARTITION BY m.ConversationID ORDER BY m.SentAt DESC) AS rn
                    FROM Messages m
                )
                SELECT 
                    c.ConversationID, 
                    c.ParticipantOneID, 
                    c.ParticipantTwoID, 
                    c.UpdatedAt,
                    CASE 
                        WHEN c.ParticipantOneID = @CurrentUserId THEN c.ParticipantTwoID 
                        ELSE c.ParticipantOneID 
                    END as OtherParticipantID,
                    CASE 
                        WHEN c.ParticipantOneID = @CurrentUserId THEN 
                            CASE 
                                WHEN EXISTS(SELECT 1 FROM ClientProfiles WHERE UserID = c.ParticipantTwoID) 
                                THEN COALESCE(cp2.CompanyName, cp2.FirstName + ' ' + cp2.LastName)
                                ELSE COALESCE(pp2.BusinessName, pp2.FirstName + ' ' + pp2.LastName)
                            END
                        ELSE 
                            CASE 
                                WHEN EXISTS(SELECT 1 FROM ClientProfiles WHERE UserID = c.ParticipantOneID) 
                                THEN COALESCE(cp1.CompanyName, cp1.FirstName + ' ' + cp1.LastName)
                                ELSE COALESCE(pp1.BusinessName, pp1.FirstName + ' ' + pp1.LastName)
                            END
                    END as OtherParticipantName,
                    lm.MessageContent AS LastMessage,
                    lm.SentAt AS LastMessageTime,
                    (SELECT COUNT(*) 
                     FROM Messages 
                     WHERE ConversationID = c.ConversationID 
                       AND ReceiverID = @CurrentUserId 
                       AND IsRead = 0) as UnreadCount
                FROM Conversations c
                LEFT JOIN PhotographerProfiles pp1 ON c.ParticipantOneID = pp1.UserID
                LEFT JOIN PhotographerProfiles pp2 ON c.ParticipantTwoID = pp2.UserID
                LEFT JOIN ClientProfiles cp1 ON c.ParticipantOneID = cp1.UserID
                LEFT JOIN ClientProfiles cp2 ON c.ParticipantTwoID = cp2.UserID
                LEFT JOIN LastMessages lm 
                    ON c.ConversationID = lm.ConversationID AND lm.rn = 1
                WHERE (c.ParticipantOneID = @CurrentUserId OR c.ParticipantTwoID = @CurrentUserId)
                  AND c.IsActive = 1
                ORDER BY COALESCE(lm.SentAt, c.CreatedAt) DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            rptConversations.DataSource = dt;
                            rptConversations.DataBind();
                            pnlNoConversations.Visible = false;
                        }
                        else
                        {
                            pnlNoConversations.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error or show message
                System.Diagnostics.Debug.WriteLine("Error loading conversations: " + ex.Message);
            }
        }

        private void LoadMessages(int conversationId)
        {
            try
            {
                // First, mark messages as read
                MarkMessagesAsRead(conversationId);

                string query = @"
                    SELECT m.MessageID, m.ConversationID, m.SenderID, m.ReceiverID, 
                           CAST(m.MessageContent AS NVARCHAR(MAX)) AS MessageContent, 
                           m.MessageType, m.SentAt, m.IsRead,
                           CASE 
                               WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = m.SenderID) 
                               THEN COALESCE(pp.BusinessName, pp.FirstName + ' ' + pp.LastName)
                               ELSE COALESCE(cp.CompanyName, cp.FirstName + ' ' + cp.LastName)
                           END as SenderName
                    FROM Messages m
                    LEFT JOIN PhotographerProfiles pp ON m.SenderID = pp.UserID
                    LEFT JOIN ClientProfiles cp ON m.SenderID = cp.UserID
                    WHERE m.ConversationID = @ConversationID
                    ORDER BY m.SentAt ASC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);

                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        rptMessages.DataSource = dt;
                        rptMessages.DataBind();

                        pnlChatArea.Visible = true;
                        pnlNoChat.Visible = false;
                        hdnCurrentConversation.Value = conversationId.ToString();
                    }
                }

                // Add JavaScript to scroll to bottom after page load
                ClientScript.RegisterStartupScript(this.GetType(), "ScrollToBottom", "scrollToBottom();", true);
            }
            catch (Exception ex)
            {
                // Log error or show message
                System.Diagnostics.Debug.WriteLine("Error loading messages: " + ex.Message);
            }
        }

        private void MarkMessagesAsRead(int conversationId)
        {
            try
            {
                string query = @"
                    UPDATE Messages 
                    SET IsRead = 1, ReadAt = GETDATE() 
                    WHERE ConversationID = @ConversationID 
                      AND ReceiverID = @CurrentUserId 
                      AND IsRead = 0";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                        cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error or show message
                System.Diagnostics.Debug.WriteLine("Error marking messages as read: " + ex.Message);
            }
        }

        protected void SendMessage(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMessage.Text) || string.IsNullOrWhiteSpace(hdnCurrentConversation.Value))
                    return;

                int conversationId = Convert.ToInt32(hdnCurrentConversation.Value);
                int receiverId = GetOtherParticipantId(conversationId);

                if (receiverId == 0)
                {
                    return; // Invalid receiver
                }

                string insertQuery = @"
                    INSERT INTO Messages (ConversationID, SenderID, ReceiverID, MessageContent, MessageType, SentAt, IsRead)
                    VALUES (@ConversationID, @SenderID, @ReceiverID, @MessageContent, @MessageType, GETDATE(), 0);
                    
                    UPDATE Conversations 
                    SET UpdatedAt = GETDATE(), LastMessageID = SCOPE_IDENTITY()
                    WHERE ConversationID = @ConversationID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                        cmd.Parameters.AddWithValue("@SenderID", currentUserId);
                        cmd.Parameters.AddWithValue("@ReceiverID", receiverId);
                        cmd.Parameters.AddWithValue("@MessageContent", txtMessage.Text.Trim());
                        cmd.Parameters.AddWithValue("@MessageType", "Text");

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                txtMessage.Text = string.Empty;
                LoadMessages(conversationId);
                LoadConversations(); // Refresh conversations to update last message
            }
            catch (Exception ex)
            {
                // Log error or show message
                System.Diagnostics.Debug.WriteLine("Error sending message: " + ex.Message);
            }
        }

        private int GetOtherParticipantId(int conversationId)
        {
            try
            {
                string query = @"
                    SELECT ParticipantOneID, ParticipantTwoID 
                    FROM Conversations 
                    WHERE ConversationID = @ConversationID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int participant1 = Convert.ToInt32(reader["ParticipantOneID"]);
                                int participant2 = Convert.ToInt32(reader["ParticipantTwoID"]);

                                return participant1 == currentUserId ? participant2 : participant1;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error or show message
                System.Diagnostics.Debug.WriteLine("Error getting other participant: " + ex.Message);
            }
            return 0;
        }

        protected void SelectConversation(object sender, CommandEventArgs e)
        {
            try
            {
                int conversationId = Convert.ToInt32(e.CommandArgument);
                LoadMessages(conversationId);
            }
            catch (Exception ex)
            {
                // Log error or show message
                System.Diagnostics.Debug.WriteLine("Error selecting conversation: " + ex.Message);
            }
        }

        // Helper methods for the frontend - FIXED METHODS
        protected string GetOtherParticipantName(object dataItem)
        {
            try
            {
                DataRowView row = (DataRowView)dataItem;
                string name = row["OtherParticipantName"]?.ToString();
                return !string.IsNullOrEmpty(name) ? name : "Unknown User";
            }
            catch
            {
                return "Unknown User";
            }
        }

        protected string GetLastMessage(object dataItem)
        {
            try
            {
                DataRowView row = (DataRowView)dataItem;
                string lastMessage = row["LastMessage"]?.ToString();

                if (!string.IsNullOrEmpty(lastMessage))
                {
                    // Truncate long messages
                    return lastMessage.Length > 50 ? lastMessage.Substring(0, 47) + "..." : lastMessage;
                }

                return "No messages yet";
            }
            catch
            {
                return "No messages yet";
            }
        }

        protected int GetUnreadCount(object dataItem)
        {
            try
            {
                DataRowView row = (DataRowView)dataItem;
                return Convert.ToInt32(row["UnreadCount"] ?? 0);
            }
            catch
            {
                return 0;
            }
        }

        protected bool IsMyMessage(object dataItem)
        {
            try
            {
                DataRowView row = (DataRowView)dataItem;
                int senderId = Convert.ToInt32(row["SenderID"]);
                return senderId == currentUserId;
            }
            catch
            {
                return false;
            }
        }

        // Method to create a new conversation - can be called from other photographer pages
        public static int CreateOrGetConversation(int participantOneId, int participantTwoId, int? bookingId = null)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                // Check if conversation already exists
                string checkQuery = @"
                    SELECT ConversationID 
                    FROM Conversations 
                    WHERE ((ParticipantOneID = @Participant1 AND ParticipantTwoID = @Participant2) 
                        OR (ParticipantOneID = @Participant2 AND ParticipantTwoID = @Participant1))
                      AND IsActive = 1";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Participant1", participantOneId);
                        cmd.Parameters.AddWithValue("@Participant2", participantTwoId);

                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                    }

                    // Create new conversation if it doesn't exist
                    string insertQuery = @"
                        INSERT INTO Conversations (ParticipantOneID, ParticipantTwoID, BookingID, CreatedAt, UpdatedAt, IsActive)
                        VALUES (@Participant1, @Participant2, @BookingID, GETDATE(), GETDATE(), 1);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Participant1", participantOneId);
                        cmd.Parameters.AddWithValue("@Participant2", participantTwoId);
                        cmd.Parameters.AddWithValue("@BookingID", bookingId ?? (object)DBNull.Value);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error or show message
                System.Diagnostics.Debug.WriteLine("Error creating conversation: " + ex.Message);
                return 0;
            }
        }
    }
}