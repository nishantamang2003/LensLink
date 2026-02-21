using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LensLink_2.Photographer
{
    public partial class BookingRequests : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("=== BOOKING REQUESTS PAGE LOAD ===");

                // Check if user is logged in and is a photographer
                if (!Login.IsUserLoggedIn() || Login.GetCurrentUserType().ToLower() != "photographer")
                {
                    Debug.WriteLine("Unauthorized access - redirecting to login");
                    Response.Redirect("~/User/Index.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (!IsPostBack)
                {
                    Debug.WriteLine("First page load - initializing data");
                    LoadEventTypes();
                    LoadBookingRequests();
                    LoadStatistics();
                }

                Debug.WriteLine("Page load completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in Page_Load: {ex.Message}");
                ShowAlert("Error loading page: " + ex.Message, "danger");
            }
        }

        private void LoadEventTypes()
        {
            try
            {
                Debug.WriteLine("Loading event types for filter");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT DISTINCT EventType 
                FROM Bookings 
                WHERE PhotographerID = @PhotographerID 
                AND EventType IS NOT NULL 
                ORDER BY EventType";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PhotographerID", GetCurrentPhotographerID());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string eventType = reader["EventType"].ToString();
                                ddlEventTypeFilter.Items.Add(new ListItem(eventType, eventType));
                            }
                        }
                    }
                }

                Debug.WriteLine($"Loaded {ddlEventTypeFilter.Items.Count - 1} event types");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading event types: {ex.Message}");
            }
        }

        private void LoadBookingRequests()
        {
            try
            {
                Debug.WriteLine("=== LOADING BOOKING REQUESTS ===");

                int photographerID = GetCurrentPhotographerID();
                Debug.WriteLine($"Loading bookings for PhotographerID: {photographerID}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = BuildBookingQuery();
                    Debug.WriteLine($"Query: {query}");

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        AddFilterParameters(cmd, photographerID);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            Debug.WriteLine($"Found {dt.Rows.Count} booking requests");

                            if (dt.Rows.Count > 0)
                            {
                                lvBookingRequests.DataSource = dt;
                                lvBookingRequests.DataBind();
                                pnlNoBookings.Visible = false;
                            }
                            else
                            {
                                lvBookingRequests.DataSource = null;
                                lvBookingRequests.DataBind();
                                pnlNoBookings.Visible = true;
                            }
                        }
                    }
                }

                Debug.WriteLine("Booking requests loaded successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading booking requests: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                ShowAlert("Error loading booking requests: " + ex.Message, "danger");
                pnlNoBookings.Visible = true;
            }
        }

        private string BuildBookingQuery()
        {
            // FIXED: Updated query to match your Bookings table structure exactly
            string baseQuery = @"
        SELECT 
            b.BookingID,
            b.ClientID,
            b.PhotographerID,
            b.CategoryID,
            b.EventDate,
            b.StartTime,
            b.EndTime,
            b.Duration,
            b.Location,
            b.EventType,
            b.Description,
            b.ClientBudget,
            b.QuotedPrice,
            b.FinalPrice,
            b.Status,
            b.PaymentStatus,
            b.BookingDate,
            b.ConfirmedAt,
            b.CompletedAt,
            b.CancelledAt,
            b.CancellationReason,
            b.SpecialRequests
        FROM Bookings b
        WHERE b.PhotographerID = @PhotographerID";

            // Apply filters
            if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
            {
                baseQuery += " AND b.Status = @Status";
            }

            if (!string.IsNullOrEmpty(ddlEventTypeFilter.SelectedValue))
            {
                baseQuery += " AND b.EventType = @EventType";
            }

            if (!string.IsNullOrEmpty(txtDateFrom.Text))
            {
                baseQuery += " AND b.EventDate >= @DateFrom";
            }

            if (!string.IsNullOrEmpty(txtDateTo.Text))
            {
                baseQuery += " AND b.EventDate <= @DateTo";
            }

            baseQuery += " ORDER BY b.BookingDate DESC";

            return baseQuery;
        }

        private void AddFilterParameters(SqlCommand cmd, int photographerID)
        {
            cmd.Parameters.AddWithValue("@PhotographerID", photographerID);

            if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@Status", ddlStatusFilter.SelectedValue);
            }

            if (!string.IsNullOrEmpty(ddlEventTypeFilter.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@EventType", ddlEventTypeFilter.SelectedValue);
            }

            if (!string.IsNullOrEmpty(txtDateFrom.Text))
            {
                cmd.Parameters.AddWithValue("@DateFrom", DateTime.Parse(txtDateFrom.Text));
            }

            if (!string.IsNullOrEmpty(txtDateTo.Text))
            {
                cmd.Parameters.AddWithValue("@DateTo", DateTime.Parse(txtDateTo.Text));
            }
        }

        private void LoadStatistics()
        {
            try
            {
                Debug.WriteLine("Loading booking statistics");

                int photographerID = GetCurrentPhotographerID();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get pending count - FIXED: Using Bookings table
                    string pendingQuery = "SELECT COUNT(*) FROM Bookings WHERE PhotographerID = @PhotographerID AND Status = 'Pending'";
                    using (SqlCommand cmd = new SqlCommand(pendingQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                        int pendingCount = (int)cmd.ExecuteScalar();
                        lblPendingCount.Text = pendingCount.ToString();
                    }

                    // Get accepted today count - FIXED: Using ConfirmedAt field
                    string acceptedTodayQuery = @"
                SELECT COUNT(*) FROM Bookings 
                WHERE PhotographerID = @PhotographerID 
                AND Status = 'Confirmed' 
                AND CAST(ConfirmedAt AS DATE) = CAST(GETDATE() AS DATE)";
                    using (SqlCommand cmd = new SqlCommand(acceptedTodayQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                        int acceptedToday = (int)cmd.ExecuteScalar();
                        lblAcceptedCount.Text = acceptedToday.ToString();
                    }

                    // Get potential revenue (pending bookings with client budget) - FIXED: Using ClientBudget
                    string revenueQuery = @"
                SELECT ISNULL(SUM(ClientBudget), 0) FROM Bookings 
                WHERE PhotographerID = @PhotographerID 
                AND Status = 'Pending' 
                AND ClientBudget IS NOT NULL";
                    using (SqlCommand cmd = new SqlCommand(revenueQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                        decimal revenue = (decimal)cmd.ExecuteScalar();
                        lblTotalRevenue.Text = "$" + revenue.ToString("N0");
                    }

                    // Get this week count - FIXED: Using BookingDate
                    string thisWeekQuery = @"
                SELECT COUNT(*) FROM Bookings 
                WHERE PhotographerID = @PhotographerID 
                AND BookingDate >= DATEADD(week, DATEDIFF(week, 0, GETDATE()), 0)";
                    using (SqlCommand cmd = new SqlCommand(thisWeekQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                        int thisWeekCount = (int)cmd.ExecuteScalar();
                        lblThisWeekCount.Text = thisWeekCount.ToString();
                    }
                }

                Debug.WriteLine("Statistics loaded successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading statistics: {ex.Message}");
            }
        }

        private int GetCurrentPhotographerID()
        {
            try
            {
                int userID = Login.GetCurrentUserID();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                        else
                        {
                            // If no PhotographerID found, use UserID
                            Debug.WriteLine("No PhotographerID found, using UserID");
                            return userID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting photographer ID: {ex.Message}");
                return Login.GetCurrentUserID(); // Fallback to UserID
            }
        }

        protected void lvBookingRequests_ItemDataBound(object sender, ListViewItemEventArgs e)
        {
            if (e.Item.ItemType == ListViewItemType.DataItem)
            {
                try
                {
                    DataRowView row = (DataRowView)e.Item.DataItem;
                    string status = row["Status"].ToString();
                    string eventType = row["EventType"]?.ToString() ?? "";

                    // Update status badge styling
                    var statusBadge = e.Item.FindControl("statusBadge") as System.Web.UI.HtmlControls.HtmlGenericControl;
                    if (statusBadge != null)
                    {
                        statusBadge.Attributes["class"] = $"status-badge status-{status.ToLower()}";
                    }

                    // Update event icon
                    var eventIcon = e.Item.FindControl("eventIcon") as System.Web.UI.HtmlControls.HtmlGenericControl;
                    if (eventIcon != null)
                    {
                        string iconClass = GetEventIcon(eventType);
                        eventIcon.InnerHtml = $"<i class=\"{iconClass}\"></i>";
                        eventIcon.Attributes["class"] = $"event-icon {GetEventIconClass(eventType)}";
                    }

                    // Set priority based on event date
                    var bookingCard = e.Item.FindControl("bookingCard") as System.Web.UI.HtmlControls.HtmlGenericControl;
                    if (bookingCard != null && row["EventDate"] != DBNull.Value)
                    {
                        DateTime eventDate = Convert.ToDateTime(row["EventDate"]);
                        TimeSpan daysUntilEvent = eventDate - DateTime.Now;

                        if (daysUntilEvent.TotalDays <= 7)
                        {
                            bookingCard.Attributes["class"] = bookingCard.Attributes["class"].Replace("priority-normal", "priority-urgent");
                        }
                        else if (daysUntilEvent.TotalDays <= 14)
                        {
                            bookingCard.Attributes["class"] = bookingCard.Attributes["class"].Replace("priority-normal", "priority-high");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error in ItemDataBound: {ex.Message}");
                }
            }
        }

        protected void lvBookingRequests_ItemCommand(object source, ListViewCommandEventArgs e)
        {
            try
            {
                int bookingID = Convert.ToInt32(e.CommandArgument);
                Debug.WriteLine($"Processing command '{e.CommandName}' for BookingID: {bookingID}");

                switch (e.CommandName)
                {
                    case "Accept":
                        AcceptBooking(e.Item, bookingID);
                        break;
                    case "Reject":
                        ShowRejectModal(bookingID);
                        break;
                    case "ViewDetails":
                        ShowBookingDetails(bookingID);
                        break;
                    case "Contact":
                        ContactClient(Convert.ToInt32(e.CommandArgument));
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in ItemCommand: {ex.Message}");
                ShowAlert("Error processing request: " + ex.Message, "danger");
            }
        }

        private void AcceptBooking(ListViewItem item, int bookingID)
        {
            try
            {
                Debug.WriteLine($"Accepting booking {bookingID}");

                // Get the quoted price from the textbox
                TextBox txtQuotePrice = item.FindControl("txtQuotePrice") as TextBox;
                TextBox txtQuoteNotes = item.FindControl("txtQuoteNotes") as TextBox;

                decimal quotedPrice = 0;
                if (txtQuotePrice != null && !string.IsNullOrEmpty(txtQuotePrice.Text))
                {
                    if (!decimal.TryParse(txtQuotePrice.Text, out quotedPrice))
                    {
                        ShowAlert("Please enter a valid quote price.", "warning");
                        return;
                    }
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // FIXED: Updated to match Bookings table structure
                    string query = @"
                UPDATE Bookings 
                SET Status = 'Confirmed', 
                    ConfirmedAt = GETDATE(),
                    QuotedPrice = @QuotedPrice,
                    FinalPrice = @QuotedPrice
                WHERE BookingID = @BookingID 
                AND PhotographerID = @PhotographerID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@PhotographerID", GetCurrentPhotographerID());
                        cmd.Parameters.AddWithValue("@QuotedPrice", quotedPrice > 0 ? (object)quotedPrice : DBNull.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Debug.WriteLine($"Booking {bookingID} accepted successfully");
                            ShowAlert("Booking request accepted successfully!", "success");

                            LoadBookingRequests();
                            LoadStatistics();
                        }
                        else
                        {
                            ShowAlert("Failed to accept booking request.", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error accepting booking: {ex.Message}");
                ShowAlert("Error accepting booking: " + ex.Message, "danger");
            }
        }

        private void ShowRejectModal(int bookingID)
        {
            try
            {
                hfRejectBookingID.Value = bookingID.ToString();
                ScriptManager.RegisterStartupScript(this, GetType(), "showRejectModal",
                    $"showRejectModal({bookingID});", true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error showing reject modal: {ex.Message}");
            }
        }

        protected void btnConfirmReject_Click(object sender, EventArgs e)
        {
            try
            {
                int bookingID = Convert.ToInt32(hfRejectBookingID.Value);
                string rejectionReason = txtRejectionReason.Text.Trim();

                Debug.WriteLine($"Rejecting booking {bookingID} with reason: {rejectionReason}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // FIXED: Updated to match Bookings table structure
                    string query = @"
                UPDATE Bookings 
                SET Status = 'Cancelled', 
                    CancelledAt = GETDATE(),
                    CancellationReason = @Reason
                WHERE BookingID = @BookingID 
                AND PhotographerID = @PhotographerID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@PhotographerID", GetCurrentPhotographerID());
                        cmd.Parameters.AddWithValue("@Reason", string.IsNullOrEmpty(rejectionReason) ? (object)DBNull.Value : rejectionReason);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Debug.WriteLine($"Booking {bookingID} rejected successfully");
                            ShowAlert("Booking request rejected.", "info");

                            LoadBookingRequests();
                            LoadStatistics();

                            // Clear the form
                            txtRejectionReason.Text = "";
                        }
                        else
                        {
                            ShowAlert("Failed to reject booking request.", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error rejecting booking: {ex.Message}");
                ShowAlert("Error rejecting booking: " + ex.Message, "danger");
            }
        }

        private void ShowBookingDetails(int bookingID)
        {
            try
            {
                Debug.WriteLine($"=== SHOW BOOKING DETAILS START ===");
                Debug.WriteLine($"BookingID: {bookingID}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    Debug.WriteLine("Opening database connection...");
                    conn.Open();
                    Debug.WriteLine("Database connection opened successfully");

                    // FIXED: Query without phone column since it doesn't exist in ClientProfiles table
                    string query = @"
            SELECT 
                b.*,
                cp.FirstName as ClientFirstName,
                cp.LastName as ClientLastName,
                cp.Email as ClientEmail,
                c.CategoryName
            FROM Bookings b
            LEFT JOIN ClientProfiles cp ON b.ClientID = cp.ClientID
            LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
            WHERE b.BookingID = @BookingID";

                    Debug.WriteLine($"Executing query: {query}");
                    Debug.WriteLine($"Parameter @BookingID = {bookingID}");

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);

                        Debug.WriteLine("Executing SQL command...");
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Debug.WriteLine("Data found! Reading booking details...");
                                Debug.WriteLine($"ClientFirstName: {reader["ClientFirstName"]}");
                                Debug.WriteLine($"ClientLastName: {reader["ClientLastName"]}");
                                Debug.WriteLine($"ClientEmail: {reader["ClientEmail"]}");
                                Debug.WriteLine($"EventType: {reader["EventType"]}");
                                Debug.WriteLine($"EventDate: {reader["EventDate"]}");
                                Debug.WriteLine($"Status: {reader["Status"]}");

                                // Build detailed view HTML
                                Debug.WriteLine("Building HTML content...");
                                string detailsHtml = BuildBookingDetailsHtml(reader);
                                Debug.WriteLine($"Generated HTML length: {detailsHtml.Length} characters");

                                pnlModalContent.Controls.Clear();
                                pnlModalContent.Controls.Add(new Literal { Text = detailsHtml });

                                Debug.WriteLine("Showing modal dialog...");
                                ScriptManager.RegisterStartupScript(this, GetType(), "showDetailsModal",
                                    @"console.log('Attempting to show booking details modal...'); 
                              var modalElement = document.getElementById('modalBookingDetails');
                              console.log('Modal element found:', modalElement);
                              if (modalElement) {
                                  var modal = new bootstrap.Modal(modalElement); 
                                  modal.show();
                                  console.log('Modal.show() called');
                              } else {
                                  console.error('Modal element not found!');
                              }", true);

                                Debug.WriteLine("Modal script registered successfully");
                            }
                            else
                            {
                                Debug.WriteLine("No data found for the given BookingID");
                                ShowAlert("Booking details not found.", "warning");
                            }
                        }
                    }
                }
                Debug.WriteLine("=== SHOW BOOKING DETAILS END ===");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== ERROR IN SHOW BOOKING DETAILS ===");
                Debug.WriteLine($"Error message: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                Debug.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                ShowAlert("Error loading booking details: " + ex.Message, "danger");
            }
        }


        private string BuildBookingDetailsHtml(SqlDataReader reader)
        {
            var html = new System.Text.StringBuilder();

            html.Append("<div class='row'>");
            html.Append("<div class='col-md-6'>");
            html.Append("<h6 class='text-primary'>Client Information</h6>");
            html.Append($"<p><strong>Name:</strong> {reader["ClientFirstName"]} {reader["ClientLastName"]}</p>");
            html.Append($"<p><strong>Email:</strong> {reader["ClientEmail"]}</p>");
            // Removed phone line since column doesn't exist
            html.Append("</div>");

            html.Append("<div class='col-md-6'>");
            html.Append("<h6 class='text-primary'>Event Details</h6>");
            html.Append($"<p><strong>Event Type:</strong> {reader["EventType"] ?? "Not specified"}</p>");
            html.Append($"<p><strong>Category:</strong> {reader["CategoryName"] ?? "Not specified"}</p>");
            html.Append($"<p><strong>Date:</strong> {Convert.ToDateTime(reader["EventDate"]).ToString("dddd, MMMM dd, yyyy")}</p>");

            if (reader["StartTime"] != DBNull.Value)
            {
                html.Append($"<p><strong>Time:</strong> {TimeSpan.Parse(reader["StartTime"].ToString()).ToString(@"hh\:mm")}");
                html.Append("</p>");
            }

            if (reader["Duration"] != DBNull.Value)
            {
                html.Append($"<p><strong>Duration:</strong> {reader["Duration"]} hours</p>");
            }

            html.Append($"<p><strong>Location:</strong> {reader["Location"] ?? "TBD"}</p>");
            html.Append("</div>");
            html.Append("</div>");

            if (!string.IsNullOrEmpty(reader["Description"]?.ToString()))
            {
                html.Append("<hr>");
                html.Append("<h6 class='text-primary'>Description</h6>");
                html.Append($"<p>{reader["Description"]}</p>");
            }

            if (!string.IsNullOrEmpty(reader["SpecialRequests"]?.ToString()))
            {
                html.Append("<hr>");
                html.Append("<h6 class='text-primary'>Special Requests</h6>");
                html.Append($"<p>{reader["SpecialRequests"]}</p>");
            }

            html.Append("<hr>");
            html.Append("<div class='row'>");
            html.Append("<div class='col-md-4'>");
            html.Append($"<p><strong>Client Budget:</strong> {(reader["ClientBudget"] != DBNull.Value ? "$" + Convert.ToDecimal(reader["ClientBudget"]).ToString("N2") : "Not specified")}</p>");
            html.Append("</div>");
            html.Append("<div class='col-md-4'>");
            html.Append($"<p><strong>Your Quote:</strong> {(reader["QuotedPrice"] != DBNull.Value ? "$" + Convert.ToDecimal(reader["QuotedPrice"]).ToString("N2") : "Not provided")}</p>");
            html.Append("</div>");
            html.Append("<div class='col-md-4'>");
            html.Append($"<p><strong>Status:</strong> <span class='badge bg-{GetStatusBadgeClass(reader["Status"].ToString())}'>{reader["Status"]}</span></p>");
            html.Append("</div>");
            html.Append("</div>");

            return html.ToString();
        }

        private void ContactClient(int clientID)
        {
            try
            {
                // Redirect to messages page with client ID parameter
                Response.Redirect($"~/Photographer/Messages.aspx?clientId={clientID}", false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error contacting client: {ex.Message}");
                ShowAlert("Error opening message: " + ex.Message, "danger");
            }
        }

        // Filter event handlers
        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookingRequests();
        }

        protected void ddlEventTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookingRequests();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            LoadBookingRequests();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            ddlStatusFilter.SelectedIndex = 0;
            ddlEventTypeFilter.SelectedIndex = 0;
            txtDateFrom.Text = "";
            txtDateTo.Text = "";
            LoadBookingRequests();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBookingRequests();
            LoadStatistics();
            ShowAlert("Data refreshed successfully!", "success");
        }

        // Helper methods
        public string GetClientName(object clientID)
        {
            try
            {
                if (clientID == null || clientID == DBNull.Value)
                    return "Unknown Client";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT FirstName, LastName FROM ClientProfiles WHERE ClientID = @ClientID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return $"{reader["FirstName"]} {reader["LastName"]}".Trim();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting client name: {ex.Message}");
            }

            return "Unknown Client";
        }

        public string GetCategoryName(object categoryID)
        {
            try
            {
                if (categoryID == null || categoryID == DBNull.Value)
                    return "General";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT CategoryName FROM Categories WHERE CategoryID = @CategoryID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "General";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting category name: {ex.Message}");
                return "General";
            }
        }

        public string GetTimeAgo(DateTime dateTime)
        {
            TimeSpan timeSpan = DateTime.Now - dateTime;

            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} minutes ago";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} hours ago";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} days ago";
            if (timeSpan.TotalDays < 30)
                return $"{(int)(timeSpan.TotalDays / 7)} weeks ago";

            return dateTime.ToString("MMM dd, yyyy");
        }

        private string GetEventIcon(string eventType)
        {
            switch (eventType?.ToLower())
            {
                case "wedding":
                    return "fas fa-heart";
                case "portrait":
                    return "fas fa-user";
                case "birthday":
                case "party":
                    return "fas fa-birthday-cake";
                case "corporate":
                case "business":
                    return "fas fa-briefcase";
                case "family":
                    return "fas fa-users";
                case "maternity":
                    return "fas fa-baby";
                case "graduation":
                    return "fas fa-graduation-cap";
                case "engagement":
                    return "fas fa-ring";
                default:
                    return "fas fa-camera";
            }
        }

        private string GetEventIconClass(string eventType)
        {
            switch (eventType?.ToLower())
            {
                case "wedding":
                case "engagement":
                    return "wedding-icon";
                case "portrait":
                case "family":
                case "maternity":
                    return "portrait-icon";
                default:
                    return "event-icon-default";
            }
        }

        private string GetStatusBadgeClass(string status)
        {
            switch (status?.ToLower())
            {
                case "pending":
                    return "warning";
                case "confirmed":
                    return "success";
                case "cancelled":
                    return "danger";
                case "completed":
                    return "info";
                default:
                    return "secondary";
            }
        }

        private void ShowAlert(string message, string type)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = $"alert-custom alert alert-{type}";
            lblAlert.Text = message;

            // Auto-hide alert after 5 seconds
            ScriptManager.RegisterStartupScript(this, GetType(), "hideAlert",
                $"setTimeout(function() {{ document.getElementById('{pnlAlert.ClientID}').style.display = 'none'; }}, 5000);", true);
        }
    }
}