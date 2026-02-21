using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

namespace LensLink_2.Client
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
            userRole = Session["UserRole"]?.ToString() ?? "Client";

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
                        string script = string.Format(@"
                            currentConversationId = {0}; 
                            document.getElementById('{1}').value = {0}; 
                            setTimeout(function() {{ 
                                var activeItem = document.querySelector('[data-conversation-id=""{0}""]'); 
                                if (activeItem) {{ 
                                    activeItem.classList.add('active'); 
                                    var participantName = activeItem.querySelector('.conversation-name span').textContent; 
                                    document.getElementById('chatParticipantName').textContent = participantName; 
                                }} 
                            }}, 100);",
                            conversationId, hdnCurrentConversation.ClientID);

                        ClientScript.RegisterStartupScript(this.GetType(), "SelectConversation", script, true);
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
                // Updated query that properly gets participant names from the correct profile tables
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
                                WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantTwoID) 
                                THEN COALESCE(pp2.BusinessName, pp2.FirstName + ' ' + pp2.LastName)
                                ELSE COALESCE(cp2.CompanyName, cp2.FirstName + ' ' + cp2.LastName)
                            END
                        ELSE 
                            CASE 
                                WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantOneID) 
                                THEN COALESCE(pp1.BusinessName, pp1.FirstName + ' ' + pp1.LastName)
                                ELSE COALESCE(cp1.CompanyName, cp1.FirstName + ' ' + cp1.LastName)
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

                // Show user-friendly error message
                string errorScript = string.Format("console.error('Error loading conversations: {0}');",
                    ex.Message.Replace("'", "\\'"));
                ClientScript.RegisterStartupScript(this.GetType(), "ConversationLoadError", errorScript, true);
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

                        // Show chat panel and hide no-chat panel
                        pnlChatArea.Visible = true;
                        pnlNoChat.Visible = false;

                        // Store current conversation ID
                        hdnCurrentConversation.Value = conversationId.ToString();

                        // Add JavaScript to handle new message display and scrolling
                        ClientScript.RegisterStartupScript(this.GetType(), "HandleNewMessage",
                            "setTimeout(function() { handleNewMessage(); }, 200);", true);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading messages: " + ex.Message);

                // Show error to user
                string errorScript = string.Format("alert('Error loading messages: {0}');",
                    ex.Message.Replace("'", "\\'"));
                ClientScript.RegisterStartupScript(this.GetType(), "MessageLoadError", errorScript, true);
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
                System.Diagnostics.Debug.WriteLine("Error marking messages as read: " + ex.Message);
            }
        }

        protected void SendMessage(object sender, EventArgs e)
        {
            try
            {
                string messageContent = SanitizeMessage(txtMessage.Text);

                if (!IsValidMessage(messageContent))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "InvalidMessage",
                        "alert('Please enter a valid message (1-2000 characters).');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(hdnCurrentConversation.Value))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "NoConversation",
                        "alert('Please select a conversation first.');", true);
                    return;
                }

                int conversationId = Convert.ToInt32(hdnCurrentConversation.Value);

                // Verify conversation access
                if (!VerifyConversationAccess(conversationId))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "AccessDenied",
                        "alert('You do not have access to this conversation.');", true);
                    return;
                }

                // Get the other participant ID
                int receiverId = GetOtherParticipantId(conversationId);
                if (receiverId == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "InvalidReceiver",
                        "alert('Invalid conversation participant.');", true);
                    return;
                }

                // Insert the message with transaction for data consistency
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Insert message
                            string insertQuery = @"
                                INSERT INTO Messages (ConversationID, SenderID, ReceiverID, MessageContent, MessageType, SentAt, IsRead)
                                VALUES (@ConversationID, @SenderID, @ReceiverID, @MessageContent, @MessageType, GETDATE(), 0);";

                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                                cmd.Parameters.AddWithValue("@SenderID", currentUserId);
                                cmd.Parameters.AddWithValue("@ReceiverID", receiverId);
                                cmd.Parameters.AddWithValue("@MessageContent", messageContent);
                                cmd.Parameters.AddWithValue("@MessageType", "Text");

                                cmd.ExecuteNonQuery();
                            }

                            // Update conversation timestamp
                            string updateQuery = @"
                                UPDATE Conversations 
                                SET UpdatedAt = GETDATE() 
                                WHERE ConversationID = @ConversationID";

                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@ConversationID", conversationId);
                                updateCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                // Clear the message input
                txtMessage.Text = "";

                // Reload messages and conversations
                LoadMessages(conversationId);
                LoadConversations();

                // Add JavaScript for smooth UX
                string successScript = string.Format(@"setTimeout(function() {{ 
                    handleNewMessage(); 
                    var input = document.getElementById('{0}');
                    if (input) {{ 
                        input.focus(); 
                        input.value = '';
                    }}
                    var sendBtn = document.querySelector('.btn-send');
                    if (sendBtn) {{
                        var originalText = sendBtn.textContent;
                        sendBtn.innerHTML = '<i class=""fas fa-check""></i> Sent';
                        sendBtn.disabled = true;
                        setTimeout(function() {{
                            sendBtn.textContent = originalText;
                            sendBtn.disabled = false;
                        }}, 1500);
                    }}
                }}, 100);", txtMessage.ClientID);

                ClientScript.RegisterStartupScript(this.GetType(), "MessageSent", successScript, true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error sending message: " + ex.Message);

                ClientScript.RegisterStartupScript(this.GetType(), "SendMessageError",
                    "alert('Error sending message. Please try again.');", true);
            }
        }

        private int GetOtherParticipantId(int conversationId)
        {
            string query = @"
                SELECT 
                    CASE 
                        WHEN ParticipantOneID = @CurrentUserId THEN ParticipantTwoID 
                        ELSE ParticipantOneID 
                    END as OtherParticipantID
                FROM Conversations 
                WHERE ConversationID = @ConversationID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                    cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        protected void SelectConversation(object sender, CommandEventArgs e)
        {
            try
            {
                int conversationId = Convert.ToInt32(e.CommandArgument);

                if (VerifyConversationAccess(conversationId))
                {
                    LoadMessages(conversationId);
                    hdnCurrentConversation.Value = conversationId.ToString();

                    // Add JavaScript to update UI
                    string script = string.Format(@"currentConversationId = {0}; 
                        setTimeout(function() {{ handleNewMessage(); }}, 100);", conversationId);
                    ClientScript.RegisterStartupScript(this.GetType(), "ConversationSelected", script, true);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error selecting conversation: " + ex.Message);

                string errorScript = string.Format("alert('Error selecting conversation: {0}');",
                    ex.Message.Replace("'", "\\'"));
                ClientScript.RegisterStartupScript(this.GetType(), "SelectConversationError", errorScript, true);
            }
        }

        // Helper methods for the frontend data binding
        protected string GetOtherParticipantName(object dataItem)
        {
            try
            {
                DataRowView row = dataItem as DataRowView;
                if (row != null && row["OtherParticipantName"] != DBNull.Value)
                {
                    return row["OtherParticipantName"].ToString();
                }
                return "Unknown User";
            }
            catch
            {
                return "Unknown User";
            }
        }

        protected int GetUnreadCount(object dataItem)
        {
            try
            {
                DataRowView row = dataItem as DataRowView;
                if (row != null && row["UnreadCount"] != DBNull.Value)
                {
                    return Convert.ToInt32(row["UnreadCount"]);
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        protected string GetLastMessage(object dataItem)
        {
            try
            {
                DataRowView row = dataItem as DataRowView;
                if (row != null && row["LastMessage"] != DBNull.Value)
                {
                    string lastMessage = row["LastMessage"].ToString();
                    // Truncate long messages for preview
                    if (lastMessage.Length > 50)
                    {
                        return lastMessage.Substring(0, 47) + "...";
                    }
                    return lastMessage;
                }
                return "No messages yet";
            }
            catch
            {
                return "No messages yet";
            }
        }

        protected bool IsMyMessage(object dataItem)
        {
            try
            {
                DataRowView row = dataItem as DataRowView;
                if (row != null && row["SenderID"] != DBNull.Value)
                {
                    int senderId = Convert.ToInt32(row["SenderID"]);
                    return senderId == currentUserId;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        protected string GetSenderName(object dataItem)
        {
            try
            {
                DataRowView row = dataItem as DataRowView;
                if (row != null && row["SenderName"] != DBNull.Value)
                {
                    return row["SenderName"].ToString();
                }
                return "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        protected string FormatMessageTime(object dateTime)
        {
            try
            {
                if (dateTime != DBNull.Value)
                {
                    DateTime dt = Convert.ToDateTime(dateTime);
                    DateTime now = DateTime.Now;

                    // If today, show time only
                    if (dt.Date == now.Date)
                    {
                        return dt.ToString("h:mm tt");
                    }
                    // If this week, show day and time
                    else if (dt > now.AddDays(-7))
                    {
                        return dt.ToString("ddd h:mm tt");
                    }
                    // Otherwise show date and time
                    else
                    {
                        return dt.ToString("MMM dd, h:mm tt");
                    }
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

        // Method to create a new conversation (useful for when starting a conversation with a photographer)
        public static int CreateConversation(int participantOneId, int participantTwoId, string connectionString)
        {
            try
            {
                // Check if conversation already exists
                string checkQuery = @"
                    SELECT ConversationID 
                    FROM Conversations 
                    WHERE ((ParticipantOneID = @ParticipantOneID AND ParticipantTwoID = @ParticipantTwoID) 
                        OR (ParticipantOneID = @ParticipantTwoID AND ParticipantTwoID = @ParticipantOneID))
                      AND IsActive = 1";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@ParticipantOneID", participantOneId);
                        checkCmd.Parameters.AddWithValue("@ParticipantTwoID", participantTwoId);

                        conn.Open();
                        object existingId = checkCmd.ExecuteScalar();

                        if (existingId != null)
                        {
                            return Convert.ToInt32(existingId);
                        }

                        // Create new conversation
                        string insertQuery = @"
                            INSERT INTO Conversations (ParticipantOneID, ParticipantTwoID, CreatedAt, UpdatedAt, IsActive)
                            OUTPUT INSERTED.ConversationID
                            VALUES (@ParticipantOneID, @ParticipantTwoID, GETDATE(), GETDATE(), 1)";

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@ParticipantOneID", participantOneId);
                            insertCmd.Parameters.AddWithValue("@ParticipantTwoID", participantTwoId);

                            object newId = insertCmd.ExecuteScalar();
                            return newId != null ? Convert.ToInt32(newId) : 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error creating conversation: " + ex.Message);
                return 0;
            }
        }

        // Method to start a conversation with a photographer (can be called from other pages)
        public static string StartConversationWithPhotographer(int clientId, int photographerId, string initialMessage, string connectionString)
        {
            try
            {
                // Create or get existing conversation
                int conversationId = CreateConversation(clientId, photographerId, connectionString);

                if (conversationId > 0 && !string.IsNullOrWhiteSpace(initialMessage))
                {
                    // Send initial message
                    string insertMessageQuery = @"
                        INSERT INTO Messages (ConversationID, SenderID, ReceiverID, MessageContent, MessageType, SentAt, IsRead)
                        VALUES (@ConversationID, @SenderID, @ReceiverID, @MessageContent, 'Text', GETDATE(), 0);
                        
                        UPDATE Conversations 
                        SET UpdatedAt = GETDATE() 
                        WHERE ConversationID = @ConversationID;";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(insertMessageQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                            cmd.Parameters.AddWithValue("@SenderID", clientId);
                            cmd.Parameters.AddWithValue("@ReceiverID", photographerId);
                            cmd.Parameters.AddWithValue("@MessageContent", initialMessage);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                return string.Format("Messages.aspx?conversationId={0}", conversationId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error starting conversation: " + ex.Message);
                return "Messages.aspx";
            }
        }

        // Method to get conversation statistics
        private ConversationStats GetConversationStats(int conversationId)
        {
            try
            {
                string query = @"
                    SELECT 
                        COUNT(*) as TotalMessages,
                        COUNT(CASE WHEN IsRead = 0 AND ReceiverID = @CurrentUserId THEN 1 END) as UnreadMessages,
                        MAX(SentAt) as LastMessageTime,
                        MIN(SentAt) as FirstMessageTime
                    FROM Messages 
                    WHERE ConversationID = @ConversationID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                        cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new ConversationStats
                                {
                                    TotalMessages = reader.GetInt32(0), // Use index 0 for first column
                                    UnreadMessages = reader.GetInt32(1), // Use index 1 for second column
                                    LastMessageTime = reader.IsDBNull(2) ?
                                        (DateTime?)null : reader.GetDateTime(2), // Use index 2 for third column
                                    FirstMessageTime = reader.IsDBNull(3) ?
                                        (DateTime?)null : reader.GetDateTime(3) // Use index 3 for fourth column
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error getting conversation stats: " + ex.Message);
            }

            return new ConversationStats();
        }

        // Method to delete/archive a conversation
        protected void ArchiveConversation(int conversationId)
        {
            try
            {
                string query = @"
                    UPDATE Conversations 
                    SET IsActive = 0, UpdatedAt = GETDATE() 
                    WHERE ConversationID = @ConversationID 
                      AND (ParticipantOneID = @CurrentUserId OR ParticipantTwoID = @CurrentUserId)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                        cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Refresh the conversation list
                            LoadConversations();

                            // Hide chat panel
                            pnlChatArea.Visible = false;
                            pnlNoChat.Visible = true;

                            ClientScript.RegisterStartupScript(this.GetType(), "ConversationArchived",
                                @"setTimeout(function() { 
                                    var successDiv = document.createElement('div'); 
                                    successDiv.className = 'success-message'; 
                                    successDiv.innerHTML = 'Conversation archived successfully'; 
                                    document.querySelector('.container-fluid').insertBefore(successDiv, document.querySelector('.message-container')); 
                                    setTimeout(function() { successDiv.remove(); }, 3000); 
                                }, 100);", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error archiving conversation: " + ex.Message);

                string errorScript = string.Format("alert('Error archiving conversation: {0}');",
                    ex.Message.Replace("'", "\\'"));
                ClientScript.RegisterStartupScript(this.GetType(), "ArchiveError", errorScript, true);
            }
        }

        // Method to search conversations
        protected void SearchConversations(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadConversations();
                    return;
                }

                string query = @"
                ;WITH LastMessages AS (
                    SELECT 
                        m.ConversationID,
                        CAST(m.MessageContent AS NVARCHAR(MAX)) AS MessageContent,
                        m.SentAt,
                        ROW_NUMBER() OVER (PARTITION BY m.ConversationID ORDER BY m.SentAt DESC) AS rn
                    FROM Messages m
                ),
                ConversationData AS (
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
                                    WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantTwoID) 
                                    THEN COALESCE(pp2.BusinessName, pp2.FirstName + ' ' + pp2.LastName)
                                    ELSE COALESCE(cp2.CompanyName, cp2.FirstName + ' ' + cp2.LastName)
                                END
                            ELSE 
                                CASE 
                                    WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantOneID) 
                                    THEN COALESCE(pp1.BusinessName, pp1.FirstName + ' ' + pp1.LastName)
                                    ELSE COALESCE(cp1.CompanyName, cp1.FirstName + ' ' + cp1.LastName)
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
                )
                SELECT * FROM ConversationData
                WHERE OtherParticipantName LIKE @SearchTerm 
                   OR LastMessage LIKE @SearchTerm
                ORDER BY COALESCE(LastMessageTime, UpdatedAt) DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        rptConversations.DataSource = dt;
                        rptConversations.DataBind();

                        if (dt.Rows.Count == 0)
                        {
                            pnlNoConversations.Visible = true;
                        }
                        else
                        {
                            pnlNoConversations.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error searching conversations: " + ex.Message);
                LoadConversations(); // Fallback to loading all conversations
            }
        }

        // Method to get message count for a conversation
        protected int GetMessageCount(int conversationId)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Messages WHERE ConversationID = @ConversationID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);

                        conn.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        // Method to get the last message in a conversation
        protected DateTime? GetLastMessageTime(int conversationId)
        {
            try
            {
                string query = "SELECT MAX(SentAt) FROM Messages WHERE ConversationID = @ConversationID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);

                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        return result != DBNull.Value ? (DateTime?)result : null;
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        // Method to check if user is online (for future real-time features)
        protected bool IsUserOnline(int userId)
        {
            try
            {
                // This could be expanded to check a user activity table
                // For now, we'll assume users are online if they've been active in the last 5 minutes
                string query = @"
                    SELECT COUNT(*) 
                    FROM UserActivity 
                    WHERE UserID = @UserID 
                      AND LastActivity > DATEADD(MINUTE, -5, GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        conn.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // Method to update user activity (call this on page load or AJAX calls)
        private void UpdateUserActivity()
        {
            try
            {
                string query = @"
                    IF EXISTS (SELECT 1 FROM UserActivity WHERE UserID = @UserID)
                        UPDATE UserActivity 
                        SET LastActivity = GETDATE(), PageUrl = @PageUrl 
                        WHERE UserID = @UserID
                    ELSE
                        INSERT INTO UserActivity (UserID, LastActivity, PageUrl) 
                        VALUES (@UserID, GETDATE(), @PageUrl)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", currentUserId);
                        cmd.Parameters.AddWithValue("@PageUrl", Request.Url.ToString());

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error updating user activity: " + ex.Message);
            }
        }

        // Method to validate message content
        private bool IsValidMessage(string messageContent)
        {
            if (string.IsNullOrWhiteSpace(messageContent))
                return false;

            // Check message length (adjust as needed)
            if (messageContent.Length > 2000)
                return false;

            // Add any other validation rules here
            // For example, checking for inappropriate content, spam, etc.

            return true;
        }

        // Method to sanitize message content
        private string SanitizeMessage(string messageContent)
        {
            if (string.IsNullOrEmpty(messageContent))
                return "";

            // Remove any potentially harmful content
            messageContent = messageContent.Trim();

            // You can add more sanitization rules here
            // For example, removing HTML tags, JavaScript, etc.

            return messageContent;
        }

        // Method to get total unread messages across all conversations
        protected int GetTotalUnreadMessages()
        {
            try
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM Messages m
                    INNER JOIN Conversations c ON m.ConversationID = c.ConversationID
                    WHERE m.ReceiverID = @CurrentUserId 
                      AND m.IsRead = 0 
                      AND c.IsActive = 1";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                        conn.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        // Method to get conversation participant info
        private ConversationParticipant GetConversationParticipant(int conversationId)
        {
            try
            {
                string query = @"
                    SELECT 
                        CASE 
                            WHEN c.ParticipantOneID = @CurrentUserId THEN c.ParticipantTwoID 
                            ELSE c.ParticipantOneID 
                        END as OtherParticipantID,
                        CASE 
                            WHEN c.ParticipantOneID = @CurrentUserId THEN 
                                CASE 
                                    WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantTwoID) 
                                    THEN COALESCE(pp2.BusinessName, pp2.FirstName + ' ' + pp2.LastName)
                                    ELSE COALESCE(cp2.CompanyName, cp2.FirstName + ' ' + cp2.LastName)
                                END
                            ELSE 
                                CASE 
                                    WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantOneID) 
                                    THEN COALESCE(pp1.BusinessName, pp1.FirstName + ' ' + pp1.LastName)
                                    ELSE COALESCE(cp1.CompanyName, cp1.FirstName + ' ' + cp1.LastName)
                                END
                        END as OtherParticipantName,
                        CASE 
                            WHEN c.ParticipantOneID = @CurrentUserId THEN 
                                CASE 
                                    WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantTwoID) 
                                    THEN 'Photographer'
                                    ELSE 'Client'
                                END
                            ELSE 
                                CASE 
                                    WHEN EXISTS(SELECT 1 FROM PhotographerProfiles WHERE UserID = c.ParticipantOneID) 
                                    THEN 'Photographer'
                                    ELSE 'Client'
                                END
                        END as OtherParticipantRole
                    FROM Conversations c
                    LEFT JOIN PhotographerProfiles pp1 ON c.ParticipantOneID = pp1.UserID
                    LEFT JOIN PhotographerProfiles pp2 ON c.ParticipantTwoID = pp2.UserID
                    LEFT JOIN ClientProfiles cp1 ON c.ParticipantOneID = cp1.UserID
                    LEFT JOIN ClientProfiles cp2 ON c.ParticipantTwoID = cp2.UserID
                    WHERE c.ConversationID = @ConversationID
                      AND (c.ParticipantOneID = @CurrentUserId OR c.ParticipantTwoID = @CurrentUserId)
                      AND c.IsActive = 1";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                        cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new ConversationParticipant
                                {
                                    UserId = Convert.ToInt32(reader["OtherParticipantID"]),  // Use Convert.ToInt32 instead of GetInt32
                                    Name = reader["OtherParticipantName"].ToString(),
                                    Role = reader["OtherParticipantRole"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("GetConversationParticipant", ex);
            }

            return null;
        }

        // Method to handle message reactions (for future enhancement)
        protected void AddMessageReaction(int messageId, string reaction)
        {
            try
            {
                string query = @"
                    IF EXISTS (SELECT 1 FROM MessageReactions WHERE MessageID = @MessageID AND UserID = @UserID)
                        UPDATE MessageReactions 
                        SET Reaction = @Reaction, CreatedAt = GETDATE()
                        WHERE MessageID = @MessageID AND UserID = @UserID
                    ELSE
                        INSERT INTO MessageReactions (MessageID, UserID, Reaction, CreatedAt)
                        VALUES (@MessageID, @UserID, @Reaction, GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MessageID", messageId);
                        cmd.Parameters.AddWithValue("@UserID", currentUserId);
                        cmd.Parameters.AddWithValue("@Reaction", reaction);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("AddMessageReaction", ex);
            }
        }

        // Error handling and logging
        private void LogError(string method, Exception ex)
        {
            try
            {
                string errorQuery = @"
                    INSERT INTO ErrorLogs (UserID, PageName, MethodName, ErrorMessage, ErrorDate)
                    VALUES (@UserID, @PageName, @MethodName, @ErrorMessage, GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(errorQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", currentUserId);
                        cmd.Parameters.AddWithValue("@PageName", "Messages.aspx");
                        cmd.Parameters.AddWithValue("@MethodName", method);
                        cmd.Parameters.AddWithValue("@ErrorMessage", ex.Message);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // If error logging fails, just write to debug
                System.Diagnostics.Debug.WriteLine(string.Format("Error in {0}: {1}", method, ex.Message));
            }
        }

        // Method to handle page unload (for cleanup)
        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Update user activity
            UpdateUserActivity();

            // Add any final JavaScript for smooth UX
            if (pnlChatArea.Visible)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "FinalizeUI",
                    @"setTimeout(function() {
                        if (typeof initializeMessaging === 'function') initializeMessaging();
                        if (typeof updateScrollButtons === 'function') updateScrollButtons();
                    }, 50);", true);
            }
        }

        // Page methods for enhanced functionality
        [WebMethod]
        public static string GetUnreadMessageCount(int userId)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;
                string query = @"
                    SELECT COUNT(*) 
                    FROM Messages 
                    WHERE ReceiverID = @UserID AND IsRead = 0";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        conn.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error getting unread count: " + ex.Message);
                return "0";
            }
        }

        [WebMethod]
        public static bool MarkConversationAsRead(int conversationId, int userId)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;
                string query = @"
                    UPDATE Messages 
                    SET IsRead = 1, ReadAt = GETDATE() 
                    WHERE ConversationID = @ConversationID 
                      AND ReceiverID = @UserID 
                      AND IsRead = 0";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ConversationID", conversationId);
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error marking conversation as read: " + ex.Message);
                return false;
            }
        }
    }

    // Helper classes
    public class ConversationStats
    {
        public int TotalMessages { get; set; }
        public int UnreadMessages { get; set; }
        public DateTime? LastMessageTime { get; set; }
        public DateTime? FirstMessageTime { get; set; }
    }

    public class ConversationParticipant
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
    }
}