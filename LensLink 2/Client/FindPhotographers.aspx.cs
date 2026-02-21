using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Diagnostics;

namespace LensLink_2.Client
{
    public partial class FindPhotographers : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;
        private int currentUserId;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/User/Index.aspx");
                return;
            }

            currentUserId = Convert.ToInt32(Session["UserID"]);

            if (!IsPostBack)
            {
                LoadPhotographers();
                LoadCategories(); // Load categories for the booking modal
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ddlModalCategory.Items.Add(new ListItem(reader["CategoryName"].ToString(), reader["CategoryID"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading categories: {ex.Message}");
            }
        }

        private void LoadPhotographers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(@"SELECT 
                pp.PhotographerID, pp.UserID, pp.FirstName, pp.LastName, pp.BusinessName, 
                MAX(CAST(pp.Bio AS NVARCHAR(MAX))) as Bio, MAX(pp.PortfolioURL) as PortfolioURL, pp.VerificationDate,
                COALESCE(AVG(CAST(r.Rating AS DECIMAL(3,2))), 0) AS AverageRating,
                COUNT(r.ReviewID) AS TotalReviews
                FROM PhotographerProfiles pp
                INNER JOIN VerificationRequests vr ON pp.PhotographerID = vr.PhotographerID
                LEFT JOIN Reviews r ON pp.PhotographerID = r.PhotographerID AND r.IsVisible = 1
                WHERE vr.Status = 'Approved'");

                    // Add search filters
                    if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                    {
                        query.Append(" AND (pp.FirstName LIKE @Search OR pp.LastName LIKE @Search OR pp.BusinessName LIKE @Search)");
                    }

                    // Remove Bio and PortfolioURL from GROUP BY since they might be text/ntext
                    query.Append(" GROUP BY pp.PhotographerID, pp.UserID, pp.FirstName, pp.LastName, pp.BusinessName, pp.VerificationDate");
                    query.Append(" ORDER BY AverageRating DESC, pp.VerificationDate DESC");

                    SqlCommand cmd = new SqlCommand(query.ToString(), conn);

                    if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text.Trim() + "%");
                    }

                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        rptPhotographers.DataSource = dt;
                        rptPhotographers.DataBind();
                        lblResultsCount.Text = $"Found {dt.Rows.Count} verified photographer(s)";
                        noResultsMessage.Visible = false;
                        photographersContainer.Visible = true;
                    }
                    else
                    {
                        rptPhotographers.DataSource = null;
                        rptPhotographers.DataBind();
                        lblResultsCount.Text = "No photographers found";
                        noResultsMessage.Visible = true;
                        photographersContainer.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error with more details
                System.Diagnostics.Debug.WriteLine($"Error in LoadPhotographers: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                lblResultsCount.Text = "Error loading photographers: " + ex.Message;
                noResultsMessage.Visible = true;
                photographersContainer.Visible = false;
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPhotographers();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadPhotographers();
        }

        protected void rptPhotographers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int photographerID = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "ViewDetails")
                {
                    ShowPhotographerDetails(photographerID);
                }
                else if (e.CommandName == "Message")
                {
                    // Get the photographer's UserID
                    int photographerUserId = GetPhotographerUserId(photographerID);
                    if (photographerUserId > 0)
                    {
                        CreateConversationAndRedirect(photographerUserId);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "error",
                            "alert('Unable to find photographer. Please try again.');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Error: {ex.Message}');", true);
            }
        }

        private int GetPhotographerUserId(int photographerID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT UserID FROM PhotographerProfiles WHERE PhotographerID = @PhotographerID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PhotographerID", photographerID);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        private void CreateConversationAndRedirect(int photographerUserId)
        {
            try
            {
                // Create or get existing conversation
                int conversationId = CreateOrGetConversation(currentUserId, photographerUserId);

                if (conversationId > 0)
                {
                    // Redirect to messages page with the conversation selected
                    Response.Redirect($"~/Client/Messages.aspx?conversationId={conversationId}");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "error",
                        "alert('Unable to create conversation. Please try again.');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        private int CreateOrGetConversation(int participantOneId, int participantTwoId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if conversation already exists
                    string checkQuery = @"
                        SELECT ConversationID 
                        FROM Conversations 
                        WHERE ((ParticipantOneID = @Participant1 AND ParticipantTwoID = @Participant2) 
                            OR (ParticipantOneID = @Participant2 AND ParticipantTwoID = @Participant1))
                          AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Participant1", participantOneId);
                        cmd.Parameters.AddWithValue("@Participant2", participantTwoId);

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                    }

                    // Create new conversation if it doesn't exist
                    string insertQuery = @"
                        INSERT INTO Conversations (ParticipantOneID, ParticipantTwoID, CreatedAt, UpdatedAt, IsActive)
                        VALUES (@Participant1, @Participant2, GETDATE(), GETDATE(), 1);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Participant1", participantOneId);
                        cmd.Parameters.AddWithValue("@Participant2", participantTwoId);

                        object result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        private void ShowPhotographerDetails(int photographerID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT pp.PhotographerID, pp.UserID, pp.FirstName, pp.LastName, pp.BusinessName, 
                    pp.Bio, pp.PortfolioURL, pp.VerificationDate, vr.ReviewDate
                    FROM PhotographerProfiles pp
                    INNER JOIN VerificationRequests vr ON pp.PhotographerID = vr.PhotographerID
                    WHERE pp.PhotographerID = @PhotographerID AND vr.Status = 'Approved'";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PhotographerID", photographerID);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int photographerUserId = Convert.ToInt32(reader["UserID"]);

                        string name = !string.IsNullOrEmpty(reader["BusinessName"].ToString()) ?
                            reader["BusinessName"].ToString() :
                            reader["FirstName"].ToString() + " " + reader["LastName"].ToString();

                        // Create photographer details
                        StringBuilder details = new StringBuilder();
                        details.Append("<div class='card'>");
                        details.Append("<div class='card-body'>");

                        details.Append("<div class='text-center mb-4'>");
                        details.AppendFormat("<h3 class='card-title text-primary'>{0}</h3>", Server.HtmlEncode(name));
                        details.Append("<span class='badge bg-success fs-6 mb-3'><i class='fas fa-check-circle me-1'></i>Verified Photographer</span>");
                        details.Append("</div>");

                        details.Append("<div class='row'>");
                        details.Append("<div class='col-md-6'>");
                        details.Append("<h5 class='text-secondary mb-3'><i class='fas fa-user me-2'></i>Personal Information</h5>");

                        if (!string.IsNullOrEmpty(reader["FirstName"].ToString()) || !string.IsNullOrEmpty(reader["LastName"].ToString()))
                        {
                            details.AppendFormat("<p><strong>Full Name:</strong> {0} {1}</p>",
                                Server.HtmlEncode(reader["FirstName"].ToString()),
                                Server.HtmlEncode(reader["LastName"].ToString()));
                        }

                        if (!string.IsNullOrEmpty(reader["BusinessName"].ToString()))
                        {
                            details.AppendFormat("<p><strong>Business Name:</strong> {0}</p>",
                                Server.HtmlEncode(reader["BusinessName"].ToString()));
                        }

                        if (reader["VerificationDate"] != DBNull.Value)
                        {
                            details.AppendFormat("<p><strong>Verified Since:</strong> <span class='text-success'>{0:MMMM d, yyyy}</span></p>",
                                Convert.ToDateTime(reader["VerificationDate"]));
                        }

                        details.Append("</div>");
                        details.Append("<div class='col-md-6'>");
                        details.Append("<h5 class='text-secondary mb-3'><i class='fas fa-info-circle me-2'></i>Professional Details</h5>");

                        if (!string.IsNullOrEmpty(reader["PortfolioURL"].ToString()))
                        {
                            string portfolioUrl = GetPortfolioUrl(reader["PortfolioURL"].ToString());
                            details.AppendFormat("<p><strong>Portfolio:</strong> <a href='{0}' target='_blank' rel='noopener noreferrer' class='text-primary'><i class='fas fa-external-link-alt me-1'></i>View Portfolio</a></p>",
                                Server.HtmlEncode(portfolioUrl));
                        }

                        if (reader["ReviewDate"] != DBNull.Value)
                        {
                            details.AppendFormat("<p><strong>Last Reviewed:</strong> {0:MMMM d, yyyy}</p>",
                                Convert.ToDateTime(reader["ReviewDate"]));
                        }

                        details.Append("</div>");
                        details.Append("</div>");

                        // Bio section
                        if (!string.IsNullOrEmpty(reader["Bio"].ToString()))
                        {
                            details.Append("<div class='mt-4'>");
                            details.Append("<h5 class='text-secondary mb-3'><i class='fas fa-quote-left me-2'></i>About</h5>");
                            details.AppendFormat("<p class='text-muted'>{0}</p>",
                                Server.HtmlEncode(reader["Bio"].ToString()));
                            details.Append("</div>");
                        }

                        // Action buttons
                        details.Append("<div class='mt-4 text-center'>");
                        details.Append("<div class='btn-group gap-2' role='group'>");
                        details.AppendFormat("<button type='button' class='btn btn-primary' onclick='startConversation({0})'><i class='fas fa-comments me-2'></i>Send Message</button>", photographerUserId);

                        string escapedName = name.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\"", "&quot;").Replace("\r", "").Replace("\n", " ");
                        details.AppendFormat("<button type='button' class='btn btn-success' onclick=\"showBookingModal({0}, {1}, '{2}')\"><i class='fas fa-calendar-plus me-2'></i>Book Now</button>",
                            photographerID,
                            photographerUserId,
                            escapedName);
                        details.Append("</div>");
                        details.Append("</div>");

                        details.Append("</div>");
                        details.Append("</div>");

                        reader.Close();

                        // Get reviews
                        string reviews = GetPhotographerReviews(photographerID);

                        // Clean content for JavaScript
                        string cleanedDetails = details.ToString()
                            .Replace("\\", "\\\\")
                            .Replace("'", "\\'")
                            .Replace("\"", "\\\"")
                            .Replace("\r", "")
                            .Replace("\n", "");

                        string cleanedReviews = reviews
                            .Replace("\\", "\\\\")
                            .Replace("'", "\\'")
                            .Replace("\"", "\\\"")
                            .Replace("\r", "")
                            .Replace("\n", "");

                        // Show the modal with both details and reviews
                        ScriptManager.RegisterStartupScript(this, GetType(), "showModal",
                            $"showPhotographerModal('{cleanedDetails}', '{cleanedReviews}');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "error",
                            "alert('Photographer not found or not verified.');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ShowPhotographerDetails: {ex.Message}");
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Error loading photographer details: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private int GetClientId(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT ClientID FROM ClientProfiles WHERE UserID = @UserID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting ClientID: {ex.Message}");
                return 0;
            }
        }

        protected void btnSubmitBooking_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the actual ClientID from the database
                int clientId = GetClientId(currentUserId);
                if (clientId == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "clientError",
                        "alert('Client profile not found. Please contact support.');", true);
                    return;
                }

                // DEBUG: Log what we're receiving
                System.Diagnostics.Debug.WriteLine($"ClientID: {clientId}");
                System.Diagnostics.Debug.WriteLine($"PhotographerID from hidden field: '{hdnSelectedPhotographerID.Value}'");
                System.Diagnostics.Debug.WriteLine($"Event Type: '{ddlModalEventType.SelectedValue}'");
                System.Diagnostics.Debug.WriteLine($"Description: '{txtModalDescription.Text}'");
                System.Diagnostics.Debug.WriteLine($"Event Date: '{txtModalEventDate.Text}'");
                System.Diagnostics.Debug.WriteLine($"Location: '{txtModalLocation.Text}'");

                // Validate required fields
                if (string.IsNullOrEmpty(hdnSelectedPhotographerID.Value))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "validationError",
                        "alert('No photographer selected. Please try again.');", true);
                    return;
                }

                if (string.IsNullOrEmpty(ddlModalEventType.SelectedValue))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "validationError",
                        "alert('Please select an event type.');", true);
                    return;
                }

                if (string.IsNullOrEmpty(txtModalDescription.Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "validationError",
                        "alert('Please provide an event description.');", true);
                    return;
                }

                if (string.IsNullOrEmpty(txtModalEventDate.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "validationError",
                        "alert('Please select an event date.');", true);
                    return;
                }

                if (string.IsNullOrEmpty(txtModalLocation.Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "validationError",
                        "alert('Please provide event location.');", true);
                    return;
                }

                // Validate event date is not in the past
                DateTime eventDate;
                if (!DateTime.TryParse(txtModalEventDate.Text, out eventDate))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "dateError",
                        "alert('Invalid date format. Please select a valid date.');", true);
                    return;
                }

                if (eventDate.Date < DateTime.Now.Date)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "dateError",
                        "alert('Please select a future date for your event.');", true);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // First, let's verify the photographer exists
                    string checkPhotographerQuery = "SELECT COUNT(*) FROM PhotographerProfiles WHERE PhotographerID = @PhotographerID";
                    using (SqlCommand checkCmd = new SqlCommand(checkPhotographerQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@PhotographerID", Convert.ToInt32(hdnSelectedPhotographerID.Value));
                        conn.Open();
                        int photographerExists = (int)checkCmd.ExecuteScalar();
                        conn.Close();

                        if (photographerExists == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "photographerError",
                                "alert('Selected photographer not found in database.');", true);
                            return;
                        }
                        System.Diagnostics.Debug.WriteLine($"Photographer exists in DB: {photographerExists > 0}");
                    }

                    // Prepare the insert query
                    string insertQuery = @"
        INSERT INTO Bookings (
            ClientID, PhotographerID, EventType, CategoryID, Description, 
            EventDate, StartTime, Duration, Location, ClientBudget, SpecialRequests, 
            Status, BookingDate
        ) VALUES (
            @ClientID, @PhotographerID, @EventType, @CategoryID, @Description,
            @EventDate, @StartTime, @Duration, @Location, @ClientBudget, @SpecialRequests,
            'Pending', GETDATE()
        )";

                    System.Diagnostics.Debug.WriteLine($"SQL Query: {insertQuery}");

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        // Add parameters with debugging
                        cmd.Parameters.AddWithValue("@ClientID", clientId); // Use the actual ClientID
                        cmd.Parameters.AddWithValue("@PhotographerID", Convert.ToInt32(hdnSelectedPhotographerID.Value));
                        cmd.Parameters.AddWithValue("@EventType", ddlModalEventType.SelectedValue);

                        // Category handling
                        if (string.IsNullOrEmpty(ddlModalCategory.SelectedValue))
                        {
                            cmd.Parameters.AddWithValue("@CategoryID", DBNull.Value);
                            System.Diagnostics.Debug.WriteLine("CategoryID: NULL");
                        }
                        else
                        {
                            int categoryId = Convert.ToInt32(ddlModalCategory.SelectedValue);
                            cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                            System.Diagnostics.Debug.WriteLine($"CategoryID: {categoryId}");
                        }

                        cmd.Parameters.AddWithValue("@Description", txtModalDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@EventDate", eventDate);

                        // Handle optional time
                        if (!string.IsNullOrEmpty(txtModalStartTime.Text))
                        {
                            TimeSpan startTime;
                            if (TimeSpan.TryParse(txtModalStartTime.Text, out startTime))
                            {
                                cmd.Parameters.AddWithValue("@StartTime", startTime);
                                System.Diagnostics.Debug.WriteLine($"StartTime: {startTime}");
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@StartTime", DBNull.Value);
                                System.Diagnostics.Debug.WriteLine("StartTime: NULL (invalid format)");
                            }
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@StartTime", DBNull.Value);
                            System.Diagnostics.Debug.WriteLine("StartTime: NULL (empty)");
                        }

                        // Handle optional duration
                        if (!string.IsNullOrEmpty(txtModalDuration.Text))
                        {
                            decimal durationDecimal;
                            if (decimal.TryParse(txtModalDuration.Text, out durationDecimal))
                            {
                                int duration = (int)Math.Round(durationDecimal);
                                cmd.Parameters.AddWithValue("@Duration", duration);
                                System.Diagnostics.Debug.WriteLine($"Duration: {duration} hours");
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@Duration", DBNull.Value);
                                System.Diagnostics.Debug.WriteLine("Duration: NULL (invalid format)");
                            }
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Duration", DBNull.Value);
                            System.Diagnostics.Debug.WriteLine("Duration: NULL (empty)");
                        }

                        cmd.Parameters.AddWithValue("@Location", txtModalLocation.Text.Trim());

                        // Handle optional budget
                        if (!string.IsNullOrEmpty(txtModalBudget.Text))
                        {
                            decimal budget;
                            if (decimal.TryParse(txtModalBudget.Text, out budget))
                            {
                                cmd.Parameters.AddWithValue("@ClientBudget", budget);
                                System.Diagnostics.Debug.WriteLine($"Budget: ${budget}");
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@ClientBudget", DBNull.Value);
                                System.Diagnostics.Debug.WriteLine("Budget: NULL (invalid format)");
                            }
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ClientBudget", DBNull.Value);
                            System.Diagnostics.Debug.WriteLine("Budget: NULL (empty)");
                        }

                        cmd.Parameters.AddWithValue("@SpecialRequests", string.IsNullOrEmpty(txtModalSpecialRequests.Text) ? (object)DBNull.Value : txtModalSpecialRequests.Text.Trim());

                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        System.Diagnostics.Debug.WriteLine($"Rows affected: {rowsAffected}");

                        if (rowsAffected > 0)
                        {
                            // Clear the form
                            ClearBookingForm();

                            ScriptManager.RegisterStartupScript(this, GetType(), "bookingSuccess",
                                @"console.log('Booking inserted successfully!');
                  alert('Booking request sent successfully! The photographer will receive your request and respond soon.'); 
                  closeBookingModal();", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "bookingError",
                                @"console.log('No rows were affected during insert');
                  alert('Failed to send booking request. Please try again.');", true);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                System.Diagnostics.Debug.WriteLine($"SQL Error Number: {sqlEx.Number}");
                ScriptManager.RegisterStartupScript(this, GetType(), "sqlException",
                    $@"console.error('SQL Error: {sqlEx.Message.Replace("'", "\\'")}');
       console.error('SQL Error Number: {sqlEx.Number}');
       alert('Database error occurred: {sqlEx.Message.Replace("'", "\\'")}');", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                ScriptManager.RegisterStartupScript(this, GetType(), "bookingException",
                    $@"console.error('Error: {ex.Message.Replace("'", "\\'")}');
       console.error('Stack Trace: {ex.StackTrace.Replace("'", "\\'")}');
       alert('An error occurred while sending your booking request: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private void ClearBookingForm()
        {
            hdnSelectedPhotographerID.Value = "";
            hdnSelectedPhotographerUserID.Value = "";
            ddlModalEventType.SelectedIndex = 0;
            ddlModalCategory.SelectedIndex = 0;
            txtModalDescription.Text = "";
            txtModalEventDate.Text = "";
            txtModalStartTime.Text = "";
            txtModalDuration.Text = "";
            txtModalLocation.Text = "";
            txtModalBudget.Text = "";
            txtModalSpecialRequests.Text = "";
        }

        // Helper methods for the frontend bindings
        protected string TruncateText(object text, int maxLength)
        {
            if (text == null) return "";
            string textString = text.ToString();
            if (textString.Length <= maxLength) return textString;
            return textString.Substring(0, maxLength) + "...";
        }

        protected string GetPortfolioUrl(string portfolioUrl)
        {
            if (string.IsNullOrEmpty(portfolioUrl)) return "";

            // If URL doesn't start with http:// or https://, add https://
            if (!portfolioUrl.StartsWith("http://") && !portfolioUrl.StartsWith("https://"))
            {
                return "https://" + portfolioUrl;
            }

            return portfolioUrl;
        }

        // Handle postback events from JavaScript
        protected override void RaisePostBackEvent(IPostBackEventHandler sourceControl, string eventArgument)
        {
            if (Request.Form["__EVENTTARGET"] == "startConversation")
            {
                int photographerUserId = Convert.ToInt32(Request.Form["__EVENTARGUMENT"]);
                CreateConversationAndRedirect(photographerUserId);
            }
            else if (Request.Form["__EVENTTARGET"] == "bookPhotographer")
            {
                // This would be handled by the booking modal, but keeping for completeness
                int photographerUserId = Convert.ToInt32(Request.Form["__EVENTARGUMENT"]);
                ScriptManager.RegisterStartupScript(this, GetType(), "showBooking",
                    $"showBookingModal(0, {photographerUserId}, 'Photographer');", true);
            }
            else
            {
                base.RaisePostBackEvent(sourceControl, eventArgument);
            }
        }


        // Method to generate star rating HTML
        protected string GetStarRating(decimal rating)
        {
            string stars = "";
            int fullStars = (int)rating;
            bool hasHalfStar = (rating - fullStars) >= 0.5m;

            // Add full stars
            for (int i = 0; i < fullStars; i++)
            {
                stars += "★";
            }

            // Add half star if needed
            if (hasHalfStar)
            {
                stars += "☆";
            }

            // Add empty stars to make it 5 total
            int totalStars = fullStars + (hasHalfStar ? 1 : 0);
            for (int i = totalStars; i < 5; i++)
            {
                stars += "☆";
            }

            return stars;
        }


        // Method to get reviews for a photographer
        private string GetPhotographerReviews(int photographerID)
        {
            StringBuilder reviewsHtml = new StringBuilder();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Get overall rating first
                    string ratingQuery = @"
                SELECT 
                    COALESCE(AVG(CAST(Rating AS DECIMAL(3,2))), 0) AS AverageRating,
                    COUNT(*) AS TotalReviews,
                    COALESCE(AVG(CAST(CommunicationRating AS DECIMAL(3,2))), 0) AS AvgCommunication,
                    COALESCE(AVG(CAST(QualityRating AS DECIMAL(3,2))), 0) AS AvgQuality,
                    COALESCE(AVG(CAST(TimelinessRating AS DECIMAL(3,2))), 0) AS AvgTimeliness,
                    COALESCE(AVG(CAST(ValueRating AS DECIMAL(3,2))), 0) AS AvgValue
                FROM Reviews 
                WHERE PhotographerID = @PhotographerID AND IsVisible = 1";

                    SqlCommand ratingCmd = new SqlCommand(ratingQuery, conn);
                    ratingCmd.Parameters.AddWithValue("@PhotographerID", photographerID);

                    conn.Open();
                    SqlDataReader ratingReader = ratingCmd.ExecuteReader();

                    if (ratingReader.Read())
                    {
                        decimal avgRating = Convert.ToDecimal(ratingReader["AverageRating"]);
                        int totalReviews = Convert.ToInt32(ratingReader["TotalReviews"]);

                        if (totalReviews > 0)
                        {
                            // Rating summary
                            reviewsHtml.Append("<div class='rating-summary mb-4 p-3 bg-light rounded'>");
                            reviewsHtml.AppendFormat("<h6>Overall Rating: <span class='star-rating'>{0}</span> <span class='rating-text'>({1:F1} out of 5)</span></h6>",
                                GetStarRating(avgRating), avgRating);
                            reviewsHtml.AppendFormat("<p class='mb-2'>Based on {0} review{1}</p>", totalReviews, totalReviews == 1 ? "" : "s");

                            // Detailed ratings
                            if (ratingReader["AvgCommunication"] != DBNull.Value)
                            {
                                reviewsHtml.Append("<div class='row small mt-2'>");
                                reviewsHtml.AppendFormat("<div class='col-6'>Communication: <span class='star-rating small'>{0}</span></div>",
                                    GetStarRating(Convert.ToDecimal(ratingReader["AvgCommunication"])));
                                reviewsHtml.AppendFormat("<div class='col-6'>Quality: <span class='star-rating small'>{0}</span></div>",
                                    GetStarRating(Convert.ToDecimal(ratingReader["AvgQuality"])));
                                reviewsHtml.AppendFormat("<div class='col-6'>Timeliness: <span class='star-rating small'>{0}</span></div>",
                                    GetStarRating(Convert.ToDecimal(ratingReader["AvgTimeliness"])));
                                reviewsHtml.AppendFormat("<div class='col-6'>Value: <span class='star-rating small'>{0}</span></div>",
                                    GetStarRating(Convert.ToDecimal(ratingReader["AvgValue"])));
                                reviewsHtml.Append("</div>");
                            }
                            reviewsHtml.Append("</div>");
                        }
                    }
                    ratingReader.Close();

                    // Get individual reviews
                    string reviewsQuery = @"
                SELECT r.Rating, r.ReviewTitle, r.ReviewContent, r.ReviewDate, r.IsVerified,
                       r.CommunicationRating, r.QualityRating, r.TimelinessRating, r.ValueRating,
                       r.PhotographerResponse, r.ResponseDate,
                       cp.FirstName, cp.LastName
                FROM Reviews r
                LEFT JOIN ClientProfiles cp ON r.ClientID = cp.ClientID
                WHERE r.PhotographerID = @PhotographerID AND r.IsVisible = 1
                ORDER BY r.ReviewDate DESC";

                    SqlCommand reviewsCmd = new SqlCommand(reviewsQuery, conn);
                    reviewsCmd.Parameters.AddWithValue("@PhotographerID", photographerID);

                    SqlDataReader reviewsReader = reviewsCmd.ExecuteReader();

                    if (!reviewsReader.HasRows)
                    {
                        reviewsHtml.Append("<div class='no-reviews'>No reviews yet</div>");
                    }
                    else
                    {
                        while (reviewsReader.Read())
                        {
                            reviewsHtml.Append("<div class='review-item'>");

                            // Review header
                            reviewsHtml.Append("<div class='review-header'>");
                            reviewsHtml.Append("<div>");

                            string reviewerName = "Anonymous";
                            if (!string.IsNullOrEmpty(reviewsReader["FirstName"]?.ToString()))
                            {
                                reviewerName = reviewsReader["FirstName"].ToString();
                                if (!string.IsNullOrEmpty(reviewsReader["LastName"]?.ToString()))
                                {
                                    reviewerName += " " + reviewsReader["LastName"].ToString().Substring(0, 1) + ".";
                                }
                            }

                            reviewsHtml.AppendFormat("<span class='reviewer-name'>{0}</span>", Server.HtmlEncode(reviewerName));

                            if (Convert.ToBoolean(reviewsReader["IsVerified"]))
                            {
                                reviewsHtml.Append("<span class='verified-review'><i class='fas fa-check-circle'></i> Verified</span>");
                            }
                            reviewsHtml.Append("</div>");

                            reviewsHtml.AppendFormat("<span class='review-date'>{0:MMM d, yyyy}</span>",
                                Convert.ToDateTime(reviewsReader["ReviewDate"]));
                            reviewsHtml.Append("</div>");

                            // Rating
                            reviewsHtml.AppendFormat("<div class='review-rating'>{0}</div>",
                                GetStarRating(Convert.ToDecimal(reviewsReader["Rating"])));

                            // Review title
                            if (!string.IsNullOrEmpty(reviewsReader["ReviewTitle"]?.ToString()))
                            {
                                reviewsHtml.AppendFormat("<h6 class='review-title'>{0}</h6>",
                                    Server.HtmlEncode(reviewsReader["ReviewTitle"].ToString()));
                            }

                            // Review content
                            if (!string.IsNullOrEmpty(reviewsReader["ReviewContent"]?.ToString()))
                            {
                                reviewsHtml.AppendFormat("<div class='review-content'>{0}</div>",
                                    Server.HtmlEncode(reviewsReader["ReviewContent"].ToString()));
                            }

                            // Photographer response
                            if (!string.IsNullOrEmpty(reviewsReader["PhotographerResponse"]?.ToString()))
                            {
                                reviewsHtml.Append("<div class='photographer-response mt-3 p-2 bg-light rounded'>");
                                reviewsHtml.Append("<small class='text-muted'><strong>Photographer Response:</strong></small><br>");
                                reviewsHtml.AppendFormat("<small>{0}</small>",
                                    Server.HtmlEncode(reviewsReader["PhotographerResponse"].ToString()));
                                if (reviewsReader["ResponseDate"] != DBNull.Value)
                                {
                                    reviewsHtml.AppendFormat("<br><small class='text-muted'>Responded on {0:MMM d, yyyy}</small>",
                                        Convert.ToDateTime(reviewsReader["ResponseDate"]));
                                }
                                reviewsHtml.Append("</div>");
                            }

                            reviewsHtml.Append("</div>");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                reviewsHtml.Clear();
                reviewsHtml.AppendFormat("<div class='alert alert-warning'>Error loading reviews: {0}</div>",
                    Server.HtmlEncode(ex.Message));
            }

            return reviewsHtml.ToString();
        }

    }
}