using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LensLink_2.Client
{
    public partial class MyBookings : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadStart",
                    "console.log('=== CLIENT MYBOOKINGS PAGE LOAD STARTED ===');", true);

                if (!Login.IsUserLoggedIn())
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "notLoggedIn",
                        "console.error('User not logged in - redirecting to login');", true);
                    Response.Redirect("~/User/Index.aspx", true);
                    return;
                }

                if (Login.GetCurrentUserType().ToLower() != "client")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "notClient",
                        "console.error('User is not a client - redirecting');", true);
                    Response.Redirect("~/Default.aspx", true);
                    return;
                }

                if (!IsPostBack)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "initialLoad",
                        "console.log('First page load - loading confirmed and completed bookings');", true);
                    LoadBookings();
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadComplete",
                    "console.log('=== CLIENT MYBOOKINGS PAGE LOAD COMPLETED ===');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadError",
                    $"console.error('Page_Load Error: {ex.Message.Replace("'", "\\'")}');", true);
                ShowMessage("An error occurred while loading your bookings. Please try again.", "danger");
            }
        }

        private void LoadBookings()
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "loadBookingsStart",
                    "console.log('=== LOADING CLIENT BOOKINGS STARTED ===');", true);

                int clientID = GetCurrentClientID();
                ScriptManager.RegisterStartupScript(this, GetType(), "clientIdLog",
                    $"console.log('Current Client ID: {clientID}');", true);

                // FIXED: Updated query to show only confirmed and completed bookings (like photographer side)
                string baseQuery = @"
                    SELECT 
                        b.BookingID,
                        b.ClientID,
                        b.PhotographerID,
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
                        b.SpecialRequests,
                        COALESCE(pp.FirstName + ' ' + pp.LastName, 'Unknown Photographer') as PhotographerName,
                        c.CategoryName
                    FROM Bookings b
                    LEFT JOIN PhotographerProfiles pp ON b.PhotographerID = pp.PhotographerID
                    LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
                    WHERE b.ClientID = @ClientID
                    AND b.Status IN ('Confirmed', 'Completed')";  // FIXED: Only show confirmed and completed bookings

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ClientID", clientID)
                };

                // Apply additional filters if needed
                if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                {
                    baseQuery += " AND b.Status = @Status";
                    parameters.Add(new SqlParameter("@Status", ddlStatusFilter.SelectedValue));
                }

                if (!string.IsNullOrEmpty(ddlPaymentFilter.SelectedValue))
                {
                    baseQuery += " AND b.PaymentStatus = @PaymentStatus";
                    parameters.Add(new SqlParameter("@PaymentStatus", ddlPaymentFilter.SelectedValue));
                }

                if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    baseQuery += @" AND (
                        COALESCE(pp.FirstName + ' ' + pp.LastName, '') LIKE @Search OR
                        b.EventType LIKE @Search OR
                        b.Location LIKE @Search
                    )";
                    parameters.Add(new SqlParameter("@Search", "%" + txtSearch.Text.Trim() + "%"));
                }

                baseQuery += " ORDER BY b.EventDate DESC";  // FIXED: Order by EventDate instead of BookingDate

                ScriptManager.RegisterStartupScript(this, GetType(), "queryLog",
                    $"console.log('Executing query for confirmed/completed bookings...');", true);

                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(baseQuery, conn))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "queryResultLog",
                    $"console.log('Found {dt.Rows.Count} confirmed/completed bookings for client');", true);

                if (dt.Rows.Count > 0)
                {
                    rptBookings.DataSource = dt;
                    rptBookings.DataBind();
                    pnlNoBookings.Visible = false;

                    ScriptManager.RegisterStartupScript(this, GetType(), "dataBindSuccess",
                        "console.log('Bookings data bound successfully to repeater');", true);
                }
                else
                {
                    rptBookings.DataSource = null;
                    rptBookings.DataBind();
                    pnlNoBookings.Visible = true;

                    ScriptManager.RegisterStartupScript(this, GetType(), "noBookingsFound",
                        "console.log('No confirmed/completed bookings found for client');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "loadBookingsError",
                    $"console.error('Error loading bookings: {ex.Message}');", true);
                ShowMessage("Error loading bookings. Please try again later.", "danger");
                pnlNoBookings.Visible = true;
            }
        }

        // ADDED: Method to get current client ID (similar to photographer side)
        private int GetCurrentClientID()
        {
            try
            {
                int userID = Login.GetCurrentUserID();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ClientID FROM ClientProfiles WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int clientID = Convert.ToInt32(result);
                            Debug.WriteLine($"Found ClientID: {clientID} for UserID: {userID}");
                            return clientID;
                        }
                        else
                        {
                            Debug.WriteLine($"No ClientID found for UserID: {userID}, using UserID as fallback");
                            return userID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting client ID: {ex.Message}");
                return Login.GetCurrentUserID(); // Fallback to UserID
            }
        }

        protected string GetPhotographerInitials(string photographerName)
        {
            try
            {
                if (string.IsNullOrEmpty(photographerName) || photographerName == "Unknown Photographer")
                {
                    return "P";
                }

                string[] nameParts = photographerName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string initials = "";

                if (nameParts.Length >= 1 && nameParts[0].Length > 0)
                {
                    initials += nameParts[0][0].ToString().ToUpper();
                }

                if (nameParts.Length >= 2 && nameParts[1].Length > 0)
                {
                    initials += nameParts[1][0].ToString().ToUpper();
                }

                return string.IsNullOrEmpty(initials) ? "P" : initials;
            }
            catch
            {
                return "P";
            }
        }

        // IMPROVED: Better formatting for time display
        protected string GetTimeDisplay(object startTime, object endTime, object duration)
        {
            try
            {
                if (startTime != DBNull.Value && startTime != null)
                {
                    TimeSpan start = TimeSpan.Parse(startTime.ToString());
                    string timeStr = start.ToString(@"hh\:mm");

                    if (endTime != DBNull.Value && endTime != null)
                    {
                        TimeSpan end = TimeSpan.Parse(endTime.ToString());
                        timeStr += " - " + end.ToString(@"hh\:mm");
                    }
                    else if (duration != DBNull.Value && duration != null)
                    {
                        int dur = Convert.ToInt32(duration);
                        timeStr += $" ({dur}h)";
                    }

                    return timeStr;
                }
                else if (duration != DBNull.Value && duration != null)
                {
                    int dur = Convert.ToInt32(duration);
                    return $"{dur} hours";
                }

                return "Time TBD";
            }
            catch
            {
                return "Time TBD";
            }
        }

        // FIXED: Updated to handle RateNow command properly with Bootstrap 5
        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int bookingID = Convert.ToInt32(e.CommandArgument);

                ScriptManager.RegisterStartupScript(this, GetType(), "itemCommandLog",
                    $"console.log('Processing command: {e.CommandName} for BookingID: {bookingID}');", true);

                switch (e.CommandName)
                {
                    case "ViewDetails":
                        Response.Redirect($"BookingDetails.aspx?id={bookingID}");
                        break;
                    case "Cancel":
                        CancelBooking(bookingID);
                        break;
                    case "PayNow":
                        Response.Redirect($"Payment.aspx?bookingId={bookingID}");
                        break;
                    case "Review":
                        Response.Redirect($"WriteReview.aspx?bookingId={bookingID}");
                        break;

                    // FIXED: Updated RateNow to work with client-side modal handling
                    case "RateNow":
                        // Check if booking exists and is completed before allowing rating
                        if (IsBookingRateable(bookingID))
                        {
                            hdnBookingID.Value = bookingID.ToString();

                            // Use Bootstrap 5 syntax for modal display
                            ScriptManager.RegisterStartupScript(this, GetType(), "showRatingModal",
                                $"showRatingModal({bookingID});", true);
                        }
                        else
                        {
                            ShowMessage("This booking cannot be rated at this time.", "warning");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "itemCommandError",
                    $"console.error('Error in ItemCommand: {ex.Message}');", true);
                ShowMessage("An error occurred while processing your request.", "danger");
            }
        }

        // ADDED: Method to check if a booking can be rated
        private bool IsBookingRateable(int bookingID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Bookings b
                        LEFT JOIN Reviews r ON b.BookingID = r.BookingID
                        WHERE b.BookingID = @BookingID 
                        AND b.ClientID = @ClientID
                        AND b.Status = 'Completed'
                        AND r.ReviewID IS NULL"; // Check that no review exists yet

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@ClientID", GetCurrentClientID());

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking if booking is rateable: {ex.Message}");
                return false;
            }
        }

        private void CancelBooking(int bookingID)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "cancelBookingStart",
                    $"console.log('Attempting to cancel booking: {bookingID}');", true);

                string checkQuery = "SELECT Status, EventDate FROM Bookings WHERE BookingID = @BookingID AND ClientID = @ClientID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@ClientID", GetCurrentClientID());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string currentStatus = reader["Status"].ToString();
                                DateTime eventDate = Convert.ToDateTime(reader["EventDate"]);

                                if (currentStatus != "Pending" && currentStatus != "Confirmed")
                                {
                                    ShowMessage("This booking cannot be cancelled.", "warning");
                                    return;
                                }

                                if (eventDate <= DateTime.Now.AddDays(1))
                                {
                                    ShowMessage("Bookings cannot be cancelled within 24 hours of the event.", "warning");
                                    return;
                                }
                            }
                            else
                            {
                                ShowMessage("Booking not found.", "danger");
                                return;
                            }
                        }
                    }

                    string updateQuery = @"
                        UPDATE Bookings 
                        SET Status = 'Cancelled',
                            CancelledAt = GETDATE(),
                            CancellationReason = 'Cancelled by client'
                        WHERE BookingID = @BookingID AND ClientID = @ClientID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@ClientID", GetCurrentClientID());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "cancelSuccess",
                                $"console.log('Booking {bookingID} cancelled successfully');", true);
                            ShowMessage("Booking cancelled successfully.", "success");
                            LoadBookings();
                        }
                        else
                        {
                            ShowMessage("Failed to cancel booking. Please try again.", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "cancelBookingError",
                    $"console.error('Error cancelling booking: {ex.Message}');", true);
                ShowMessage("An error occurred while cancelling the booking.", "danger");
            }
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookings();
        }

        protected void ddlPaymentFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookings();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            ddlStatusFilter.SelectedIndex = 0;
            ddlPaymentFilter.SelectedIndex = 0;
            txtSearch.Text = "";
            LoadBookings();
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }

        // IMPROVED: Better validation and error handling for rating submission
        protected void btnSubmitRating_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hdnBookingID.Value))
                {
                    ShowMessage("Invalid booking ID. Please try again.", "danger");
                    return;
                }

                int bookingID = Convert.ToInt32(hdnBookingID.Value);
                int clientID = GetCurrentClientID();

                // Validate ratings
                if (string.IsNullOrEmpty(hdnOverallRating.Value) || hdnOverallRating.Value == "0")
                {
                    ShowMessage("Please provide an overall rating.", "warning");
                    return;
                }

                // Get ratings from hidden fields with validation
                int overallRating = Convert.ToInt32(hdnOverallRating.Value);
                int communicationRating = string.IsNullOrEmpty(hdnCommunicationRating.Value) ? 0 : Convert.ToInt32(hdnCommunicationRating.Value);
                int qualityRating = string.IsNullOrEmpty(hdnQualityRating.Value) ? 0 : Convert.ToInt32(hdnQualityRating.Value);
                int timelinessRating = string.IsNullOrEmpty(hdnTimelinessRating.Value) ? 0 : Convert.ToInt32(hdnTimelinessRating.Value);
                int valueRating = string.IsNullOrEmpty(hdnValueRating.Value) ? 0 : Convert.ToInt32(hdnValueRating.Value);

                string reviewTitle = txtReviewTitle.Text.Trim();
                string reviewContent = txtReviewContent.Text.Trim();

                // Check if review already exists
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check for existing review
                    string checkQuery = "SELECT COUNT(*) FROM Reviews WHERE BookingID = @BookingID AND ClientID = @ClientID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@BookingID", bookingID);
                        checkCmd.Parameters.AddWithValue("@ClientID", clientID);

                        int existingReviews = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existingReviews > 0)
                        {
                            ShowMessage("You have already reviewed this booking.", "info");
                            ClearRatingForm();
                            ScriptManager.RegisterStartupScript(this, GetType(), "hideRatingModal",
                                "bootstrap.Modal.getInstance(document.getElementById('ratingModal')).hide();", true);
                            return;
                        }
                    }

                    // Insert review into database
                    string query = @"
                        INSERT INTO Reviews (BookingID, ClientID, PhotographerID, Rating, ReviewTitle, ReviewContent, 
                                           CommunicationRating, QualityRating, TimelinessRating, ValueRating, 
                                           IsVerified, IsVisible, ReviewDate)
                        SELECT @BookingID, @ClientID, b.PhotographerID, @Rating, @ReviewTitle, @ReviewContent,
                               @CommunicationRating, @QualityRating, @TimelinessRating, @ValueRating,
                               1, 1, GETDATE()
                        FROM Bookings b 
                        WHERE b.BookingID = @BookingID AND b.ClientID = @ClientID AND b.Status = 'Completed'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@ClientID", clientID);
                        cmd.Parameters.AddWithValue("@Rating", overallRating);
                        cmd.Parameters.AddWithValue("@ReviewTitle", string.IsNullOrEmpty(reviewTitle) ? DBNull.Value : (object)reviewTitle);
                        cmd.Parameters.AddWithValue("@ReviewContent", string.IsNullOrEmpty(reviewContent) ? DBNull.Value : (object)reviewContent);
                        cmd.Parameters.AddWithValue("@CommunicationRating", communicationRating);
                        cmd.Parameters.AddWithValue("@QualityRating", qualityRating);
                        cmd.Parameters.AddWithValue("@TimelinessRating", timelinessRating);
                        cmd.Parameters.AddWithValue("@ValueRating", valueRating);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ShowMessage("Thank you for your review! Your feedback has been submitted successfully.", "success");
                            LoadBookings(); // Refresh the bookings list
                            ClearRatingForm();

                            // Hide modal with Bootstrap 5 syntax
                            ScriptManager.RegisterStartupScript(this, GetType(), "hideRatingModal",
                                "bootstrap.Modal.getInstance(document.getElementById('ratingModal')).hide();", true);
                        }
                        else
                        {
                            ShowMessage("Unable to submit review. Please ensure the booking is completed.", "warning");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "submitRatingError",
                    $"console.error('Error submitting rating: {ex.Message}');", true);
                ShowMessage("Error submitting review: " + ex.Message, "danger");
            }
        }

        private void ClearRatingForm()
        {
            hdnBookingID.Value = "";
            hdnOverallRating.Value = "";
            hdnCommunicationRating.Value = "";
            hdnQualityRating.Value = "";
            hdnTimelinessRating.Value = "";
            hdnValueRating.Value = "";
            txtReviewTitle.Text = "";
            txtReviewContent.Text = "";
        }

        // ADD THIS TO YOUR EXISTING MyBookings.aspx.cs FILE

        // ADDED: Payment processing method
        protected void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hdnPaymentBookingID.Value) ||
                    string.IsNullOrEmpty(hdnPaymentAmount.Value) ||
                    string.IsNullOrEmpty(hdnSelectedPaymentMethod.Value))
                {
                    ShowMessage("Invalid payment information. Please try again.", "danger");
                    return;
                }

                int bookingID = Convert.ToInt32(hdnPaymentBookingID.Value);
                decimal amount = Convert.ToDecimal(hdnPaymentAmount.Value);
                string paymentMethod = hdnSelectedPaymentMethod.Value;
                int clientID = GetCurrentClientID();

                ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentLog",
                    $"console.log('Processing payment - BookingID: {bookingID}, Amount: {amount}, Method: {paymentMethod}');", true);

                // Validate booking before processing payment
                if (!ValidateBookingForPayment(bookingID, clientID))
                {
                    ShowMessage("Invalid booking or payment not allowed for this booking.", "danger");
                    return;
                }

                // Process payment based on selected method
                bool paymentSuccess = ProcessPaymentByMethod(bookingID, amount, paymentMethod, clientID);

                if (paymentSuccess)
                {
                    ShowMessage("Payment processed successfully!", "success");
                    LoadBookings(); // Refresh the bookings list

                    // Show success modal
                    ScriptManager.RegisterStartupScript(this, GetType(), "showPaymentSuccess",
                        "showPaymentSuccess();", true);
                }
                else
                {
                    ShowMessage("Payment processing failed. Please try again.", "danger");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentError",
                    $"console.error('Error processing payment: {ex.Message.Replace("'", "\\'")}');", true);
                ShowMessage("An error occurred while processing payment: " + ex.Message, "danger");
            }
        }

        // ADDED: Validate booking for payment
        private bool ValidateBookingForPayment(int bookingID, int clientID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT Status, PaymentStatus, FinalPrice, QuotedPrice, ClientBudget
                FROM Bookings 
                WHERE BookingID = @BookingID AND ClientID = @ClientID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@ClientID", clientID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string status = reader["Status"].ToString();
                                string paymentStatus = reader["PaymentStatus"].ToString();

                                // Only allow payment for Confirmed or Completed bookings with Pending payment
                                if ((status == "Confirmed" || status == "Completed") && paymentStatus == "Pending")
                                {
                                    // Check if there's a valid amount to pay
                                    object finalPrice = reader["FinalPrice"];
                                    object quotedPrice = reader["QuotedPrice"];
                                    object clientBudget = reader["ClientBudget"];

                                    if (finalPrice != DBNull.Value || quotedPrice != DBNull.Value || clientBudget != DBNull.Value)
                                    {
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error validating booking for payment: {ex.Message}");
                return false;
            }
        }

        // ADDED: Process payment based on selected method
        // ADDED: Process payment based on selected method
        private bool ProcessPaymentByMethod(int bookingID, decimal amount, string paymentMethod, int clientID)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentDebug1",
                    $"console.log('ProcessPaymentByMethod called - BookingID: {bookingID}, Amount: {amount}, Method: {paymentMethod}, ClientID: {clientID}');", true);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentDebug2",
                        "console.log('Database connection opened successfully');", true);

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // FIXED: All payment methods now result in "Completed" status
                            string paymentStatus = "Completed";
                            string transactionID = GenerateTransactionID();
                            string paymentType = GetPaymentType(paymentMethod);
                            decimal platformFee = CalculatePlatformFee(amount);
                            decimal photographerEarnings = amount - platformFee;

                            ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentDebug3",
                                $"console.log('Payment details - Status: {paymentStatus}, TransactionID: {transactionID}, Type: {paymentType}');", true);

                            // Insert payment record into your [dbo].[Payments] table
                            string insertPaymentQuery = @"
                        INSERT INTO [dbo].[Payments] 
                        (BookingID, Amount, PaymentMethod, PaymentType, TransactionID, 
                         PaymentGateway, Status, ProcessedAt, PlatformFee, PhotographerEarnings)
                        VALUES 
                        (@BookingID, @Amount, @PaymentMethod, @PaymentType, @TransactionID, 
                         @PaymentGateway, @Status, @ProcessedAt, @PlatformFee, @PhotographerEarnings)";

                            using (SqlCommand cmd = new SqlCommand(insertPaymentQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BookingID", bookingID);
                                cmd.Parameters.AddWithValue("@Amount", amount);
                                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                cmd.Parameters.AddWithValue("@PaymentType", paymentType);
                                cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                                cmd.Parameters.AddWithValue("@PaymentGateway", GetPaymentGateway(paymentMethod));
                                cmd.Parameters.AddWithValue("@Status", "Completed"); // Always Completed
                                cmd.Parameters.AddWithValue("@ProcessedAt", DateTime.Now); // Always current time
                                cmd.Parameters.AddWithValue("@PlatformFee", platformFee);
                                cmd.Parameters.AddWithValue("@PhotographerEarnings", photographerEarnings);

                                int paymentRows = cmd.ExecuteNonQuery();
                                ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentDebug4",
                                    $"console.log('Payment inserted successfully: {paymentRows} rows affected, Status: Completed');", true);
                            }

                            // Update booking payment status to "Paid" for all payment methods
                            string updateBookingQuery = @"
                        UPDATE [dbo].[Bookings] 
                        SET PaymentStatus = @PaymentStatus
                        WHERE BookingID = @BookingID";

                            using (SqlCommand cmd = new SqlCommand(updateBookingQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PaymentStatus", "Paid"); // Always Paid
                                cmd.Parameters.AddWithValue("@BookingID", bookingID);

                                int bookingRows = cmd.ExecuteNonQuery();
                                ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentDebug5",
                                    $"console.log('Booking payment status updated: {bookingRows} rows affected, Status: Paid');", true);
                            }

                            // Commit the transaction
                            transaction.Commit();

                            ScriptManager.RegisterStartupScript(this, GetType(), "paymentProcessed",
                                $"console.log('Payment completed successfully - TransactionID: {transactionID}, Database Status: Completed');", true);

                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentError2",
                                $"console.error('Error in payment transaction: {ex.Message.Replace("'", "\\'")}');", true);
                            Debug.WriteLine($"Error in payment transaction: {ex.Message}");
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "processPaymentError3",
                    $"console.error('Error processing payment: {ex.Message.Replace("'", "\\'")}');", true);
                Debug.WriteLine($"Error processing payment: {ex.Message}");
                return false;
            }
        }
        private bool ProcessBankTransferPayment(decimal amount, string transactionID)
        {
            try
            {
                // In production, you might want to:
                // 1. Generate payment instructions for the client
                // 2. Send email with bank details
                // 3. Set up a verification process
                // For demo purposes, we'll mark it as successful immediately

                ScriptManager.RegisterStartupScript(this, GetType(), "bankTransferSuccess",
                    $"console.log('Bank transfer payment processed - Amount: ${amount}, TransactionID: {transactionID}');", true);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error processing bank transfer payment: {ex.Message}");
                return false;
            }
        }
        private bool ProcessCashPayment(decimal amount, string transactionID)
        {
            try
            {
                // In production, you might want to:
                // 1. Generate a payment voucher
                // 2. Send instructions to both client and photographer
                // 3. Set up confirmation process
                // For demo purposes, we'll mark it as successful immediately

                ScriptManager.RegisterStartupScript(this, GetType(), "cashPaymentSuccess",
                    $"console.log('Cash payment processed - Amount: ${amount}, TransactionID: {transactionID}');", true);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error processing cash payment: {ex.Message}");
                return false;
            }
        }

        // ADDED: Simulate online payment processing (replace with actual gateway integration)
        private bool ProcessOnlinePayment(decimal amount, string transactionID)
        {
            try
            {
                // In production, integrate with payment gateways like Stripe, PayPal, etc.
                // For demo purposes, we'll simulate a successful payment

                // Simulate processing time
                System.Threading.Thread.Sleep(1000);

                // UPDATED: Always return true for demo purposes (100% success rate)
                // In production, handle actual gateway responses
                ScriptManager.RegisterStartupScript(this, GetType(), "onlinePaymentSuccess",
                    $"console.log('Online payment successful - Amount: ${amount}, TransactionID: {transactionID}');", true);
                return true;

                // For production use:
                /*
                // Simulate 95% success rate
                Random random = new Random();
                bool success = random.NextDouble() > 0.05; // 95% success rate

                if (success)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "onlinePaymentSuccess",
                        $"console.log('Online payment successful - Amount: ${amount}, TransactionID: {transactionID}');", true);
                    return true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "onlinePaymentFailed",
                        $"console.log('Online payment failed - TransactionID: {transactionID}');", true);
                    return false;
                }
                */
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error processing online payment: {ex.Message}");
                return false;
            }
        }

        // ADDED: Generate unique transaction ID
        private string GenerateTransactionID()
        {
            return "TXN_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" +
                   Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }

        // ADDED: Get payment type based on method
        private string GetPaymentType(string paymentMethod)
        {
            switch (paymentMethod.ToLower())
            {
                case "online":
                    return "Credit Card";
                case "check":
                    return "Bank Transfer";
                case "cash":
                    return "Cash";
                default:
                    return "Other";
            }
        }

        // ADDED: Get payment gateway based on method
        private string GetPaymentGateway(string paymentMethod)
        {
            switch (paymentMethod.ToLower())
            {
                case "online":
                    return "LensLink Payment Gateway";
                case "check":
                    return "Bank Transfer";
                case "cash":
                    return "In Person";
                default:
                    return "Manual";
            }
        }

        // ADDED: Calculate platform fee (e.g., 5% of transaction)
        private decimal CalculatePlatformFee(decimal amount)
        {
            decimal feePercentage = 0.05m; // 5% platform fee
            return Math.Round(amount * feePercentage, 2);
        }

        // ADDED: Log payment activity
        private void LogPaymentActivity(int bookingID, int clientID, string activity, SqlConnection conn, SqlTransaction transaction)
        {
            try
            {
                string query = @"
            INSERT INTO BookingActivities (BookingID, UserID, UserType, Activity, ActivityDate)
            VALUES (@BookingID, @UserID, 'Client', @Activity, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@UserID", clientID);
                    cmd.Parameters.AddWithValue("@Activity", activity);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error logging payment activity: {ex.Message}");
                // Don't throw here as it's just logging
            }
        }

        // ADDED: Get payment history for a booking
        public DataTable GetPaymentHistory(int bookingID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    p.PaymentID,
                    p.Amount,
                    p.PaymentMethod,
                    p.PaymentType,
                    p.TransactionID,
                    p.PaymentGateway,
                    p.Status,
                    p.ProcessedAt,
                    p.RefundedAt,
                    p.RefundReason,
                    p.PlatformFee,
                    p.PhotographerEarnings
                FROM Payments p
                WHERE p.BookingID = @BookingID
                ORDER BY p.ProcessedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting payment history: {ex.Message}");
                return new DataTable();
            }
        }

        // ADDED: Process refund (for admin/photographer use)
        public bool ProcessRefund(int paymentID, string refundReason, decimal? refundAmount = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Get payment details
                            string getPaymentQuery = "SELECT BookingID, Amount, Status FROM Payments WHERE PaymentID = @PaymentID";
                            int bookingID = 0;
                            decimal originalAmount = 0;
                            string currentStatus = "";

                            using (SqlCommand cmd = new SqlCommand(getPaymentQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        bookingID = Convert.ToInt32(reader["BookingID"]);
                                        originalAmount = Convert.ToDecimal(reader["Amount"]);
                                        currentStatus = reader["Status"].ToString();
                                    }
                                    else
                                    {
                                        transaction.Rollback();
                                        return false;
                                    }
                                }
                            }

                            if (currentStatus != "Completed")
                            {
                                transaction.Rollback();
                                return false;
                            }

                            decimal actualRefundAmount = refundAmount ?? originalAmount;

                            // Update payment record
                            string updatePaymentQuery = @"
                        UPDATE Payments 
                        SET Status = 'Refunded',
                            RefundedAt = GETDATE(),
                            RefundReason = @RefundReason
                        WHERE PaymentID = @PaymentID";

                            using (SqlCommand cmd = new SqlCommand(updatePaymentQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                                cmd.Parameters.AddWithValue("@RefundReason", refundReason);
                                cmd.ExecuteNonQuery();
                            }

                            // Update booking payment status
                            string updateBookingQuery = @"
                        UPDATE Bookings 
                        SET PaymentStatus = 'Refunded'
                        WHERE BookingID = @BookingID";

                            using (SqlCommand cmd = new SqlCommand(updateBookingQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BookingID", bookingID);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            Debug.WriteLine($"Error in refund transaction: {ex.Message}");
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error processing refund: {ex.Message}");
                return false;
            }
        }

        // ADDED: Get payment statistics (for admin dashboard)
        public Dictionary<string, object> GetPaymentStatistics(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    COUNT(*) as TotalPayments,
                    SUM(CASE WHEN Status = 'Completed' THEN Amount ELSE 0 END) as TotalRevenue,
                    SUM(CASE WHEN Status = 'Completed' THEN PlatformFee ELSE 0 END) as TotalPlatformFees,
                    SUM(CASE WHEN Status = 'Completed' THEN PhotographerEarnings ELSE 0 END) as TotalPhotographerEarnings,
                    COUNT(CASE WHEN Status = 'Completed' THEN 1 END) as CompletedPayments,
                    COUNT(CASE WHEN Status = 'Pending' THEN 1 END) as PendingPayments,
                    COUNT(CASE WHEN Status = 'Failed' THEN 1 END) as FailedPayments,
                    COUNT(CASE WHEN Status = 'Refunded' THEN 1 END) as RefundedPayments
                FROM Payments 
                WHERE (@StartDate IS NULL OR ProcessedAt >= @StartDate)
                AND (@EndDate IS NULL OR ProcessedAt <= @EndDate)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@EndDate", endDate ?? (object)DBNull.Value);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Dictionary<string, object>
                        {
                            {"TotalPayments", reader["TotalPayments"]},
                            {"TotalRevenue", reader["TotalRevenue"]},
                            {"TotalPlatformFees", reader["TotalPlatformFees"]},
                            {"TotalPhotographerEarnings", reader["TotalPhotographerEarnings"]},
                            {"CompletedPayments", reader["CompletedPayments"]},
                            {"PendingPayments", reader["PendingPayments"]},
                            {"FailedPayments", reader["FailedPayments"]},
                            {"RefundedPayments", reader["RefundedPayments"]}
                        };
                            }
                        }
                    }
                }
                return new Dictionary<string, object>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting payment statistics: {ex.Message}");
                return new Dictionary<string, object>();
            }
        }
    }
}