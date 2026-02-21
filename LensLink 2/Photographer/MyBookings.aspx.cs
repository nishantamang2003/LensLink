using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LensLink_2.Photographer
{
    public partial class MyBookings : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("=== MY BOOKINGS PAGE LOAD START ===");

                // Add client-side logging
                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadLog",
                    "console.log('My Bookings page loading...');", true);

                // Check if user is logged in and is a photographer
                if (!Login.IsUserLoggedIn() || Login.GetCurrentUserType().ToLower() != "photographer")
                {
                    Debug.WriteLine("Unauthorized access - redirecting to login");
                    ScriptManager.RegisterStartupScript(this, GetType(), "unauthorizedLog",
                        "console.warn('Unauthorized access - user not logged in or not photographer');", true);
                    Response.Redirect("~/User/Index.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                Debug.WriteLine($"User logged in successfully. UserType: {Login.GetCurrentUserType()}");
                ScriptManager.RegisterStartupScript(this, GetType(), "userAuthLog",
                    $"console.log('User authenticated successfully. UserType: {Login.GetCurrentUserType()}');", true);

                if (!IsPostBack)
                {
                    Debug.WriteLine("First page load - loading bookings");
                    ScriptManager.RegisterStartupScript(this, GetType(), "firstLoadLog",
                        "console.log('First page load - loading bookings');", true);
                    LoadPhotographerBookings();
                }

                Debug.WriteLine("My Bookings page loaded successfully");
                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadCompleteLog",
                    "console.log('My Bookings page loaded successfully');", true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== ERROR IN PAGE LOAD ===");
                Debug.WriteLine($"Error: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadErrorLog",
                    $"console.error('Error in Page_Load: {ex.Message}');", true);

                ShowErrorMessage("Error loading page: " + ex.Message);
            }
        }

        private void LoadPhotographerBookings()
        {
            try
            {
                Debug.WriteLine("=== LOADING PHOTOGRAPHER BOOKINGS START ===");

                ScriptManager.RegisterStartupScript(this, GetType(), "loadBookingsStartLog",
                    "console.log('Starting to load photographer bookings...');", true);

                int photographerID = GetCurrentPhotographerID();
                Debug.WriteLine($"Loading bookings for PhotographerID: {photographerID}");

                ScriptManager.RegisterStartupScript(this, GetType(), "photographerIdLog",
                    $"console.log('Loading bookings for PhotographerID: {photographerID}');", true);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    Debug.WriteLine("Opening database connection...");
                    ScriptManager.RegisterStartupScript(this, GetType(), "dbConnectLog",
                        "console.log('Opening database connection...');", true);

                    conn.Open();
                    Debug.WriteLine("Database connection opened successfully");

                    // FIXED: Removed Phone column that doesn't exist in ClientProfiles table
                    string query = @"
                        SELECT 
                            b.BookingID,
                            b.ClientID,
                            b.EventType, 
                            b.EventDate, 
                            b.StartTime, 
                            b.EndTime, 
                            b.Duration,
                            b.Location,
                            b.Description,
                            b.ClientBudget, 
                            b.QuotedPrice, 
                            b.FinalPrice,
                            b.Status, 
                            b.PaymentStatus,
                            b.BookingDate,
                            b.ConfirmedAt,
                            b.CompletedAt,
                            b.SpecialRequests,
                            cp.FirstName as ClientFirstName,
                            cp.LastName as ClientLastName,
                            cp.Email as ClientEmail,
                            c.CategoryName
                        FROM Bookings b
                        LEFT JOIN ClientProfiles cp ON b.ClientID = cp.ClientID
                        LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
                        WHERE b.PhotographerID = @PhotographerID
                        AND b.Status IN ('Confirmed', 'Completed')
                        ORDER BY b.EventDate DESC";

                    Debug.WriteLine($"Executing query: {query}");
                    Debug.WriteLine($"Parameter @PhotographerID = {photographerID}");

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PhotographerID", photographerID);

                        Debug.WriteLine("Executing SQL command...");
                        ScriptManager.RegisterStartupScript(this, GetType(), "sqlExecuteLog",
                            "console.log('Executing SQL command to fetch bookings...');", true);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            Debug.WriteLine($"SQL query executed successfully. Found {dt.Rows.Count} confirmed/completed bookings");
                            ScriptManager.RegisterStartupScript(this, GetType(), "queryResultLog",
                                $"console.log('Query executed successfully. Found {dt.Rows.Count} bookings');", true);

                            // Log details of each booking found
                            for (int i = 0; i < Math.Min(dt.Rows.Count, 5); i++) // Log first 5 bookings
                            {
                                DataRow row = dt.Rows[i];
                                Debug.WriteLine($"Booking {i + 1}: ID={row["BookingID"]}, Event={row["EventType"]}, Date={row["EventDate"]}, Status={row["Status"]}");
                            }

                            if (dt.Rows.Count > 0)
                            {
                                Debug.WriteLine("Binding data to repeater...");
                                ScriptManager.RegisterStartupScript(this, GetType(), "bindingDataLog",
                                    "console.log('Binding booking data to repeater...');", true);

                                rptBookings.DataSource = dt;
                                rptBookings.DataBind();
                                rptBookings.Visible = true;
                                lblNoBookings.Visible = false;

                                Debug.WriteLine("Data bound successfully to repeater");
                                ScriptManager.RegisterStartupScript(this, GetType(), "dataBindSuccessLog",
                                    "console.log('Data bound successfully to repeater');", true);
                            }
                            else
                            {
                                Debug.WriteLine("No bookings found - showing 'no bookings' message");
                                ScriptManager.RegisterStartupScript(this, GetType(), "noBookingsLog",
                                    "console.log('No confirmed/completed bookings found');", true);

                                rptBookings.Visible = false;
                                lblNoBookings.Visible = true;
                                lblNoBookings.Text = "You don't have any confirmed bookings yet.";
                            }
                        }
                    }
                }

                Debug.WriteLine("=== LOADING PHOTOGRAPHER BOOKINGS COMPLETE ===");
                ScriptManager.RegisterStartupScript(this, GetType(), "loadCompleteLog",
                    "console.log('Bookings loaded successfully');", true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== ERROR LOADING BOOKINGS ===");
                Debug.WriteLine($"Error message: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                Debug.WriteLine($"Inner exception: {ex.InnerException?.Message}");

                ScriptManager.RegisterStartupScript(this, GetType(), "loadBookingsErrorLog",
                    $"console.error('Error loading bookings: {ex.Message}');", true);

                ShowErrorMessage("Error loading bookings: " + ex.Message);

                rptBookings.Visible = false;
                lblNoBookings.Visible = true;
                lblNoBookings.Text = "Error loading bookings. Please try again later.";
            }
        }

        private int GetCurrentPhotographerID()
        {
            try
            {
                Debug.WriteLine("=== GETTING PHOTOGRAPHER ID START ===");
                int userID = Login.GetCurrentUserID();
                Debug.WriteLine($"Current UserID: {userID}");

                ScriptManager.RegisterStartupScript(this, GetType(), "getCurrentUserLog",
                    $"console.log('Getting PhotographerID for UserID: {userID}');", true);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                    Debug.WriteLine($"Executing query: {query}");

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int photographerID = Convert.ToInt32(result);
                            Debug.WriteLine($"Found PhotographerID: {photographerID}");

                            ScriptManager.RegisterStartupScript(this, GetType(), "photographerFoundLog",
                                $"console.log('Found PhotographerID: {photographerID}');", true);

                            return photographerID;
                        }
                        else
                        {
                            Debug.WriteLine("No PhotographerID found in PhotographerProfiles, using UserID as fallback");

                            ScriptManager.RegisterStartupScript(this, GetType(), "photographerNotFoundLog",
                                $"console.warn('No PhotographerID found, using UserID as fallback: {userID}');", true);

                            return userID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== ERROR GETTING PHOTOGRAPHER ID ===");
                Debug.WriteLine($"Error: {ex.Message}");

                ScriptManager.RegisterStartupScript(this, GetType(), "getPhotographerIdErrorLog",
                    $"console.error('Error getting photographer ID: {ex.Message}');", true);

                int fallbackUserID = Login.GetCurrentUserID();
                Debug.WriteLine($"Using fallback UserID: {fallbackUserID}");
                return fallbackUserID;
            }
        }

        protected void rptBookings_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                try
                {
                    Debug.WriteLine("=== BINDING REPEATER ITEM ===");
                    DataRowView row = (DataRowView)e.Item.DataItem;
                    string status = row["Status"].ToString();
                    string bookingID = row["BookingID"].ToString();

                    Debug.WriteLine($"Binding BookingID: {bookingID}, Status: {status}");

                    // Update status label
                    Label lblStatus = (Label)e.Item.FindControl("lblStatus");
                    if (lblStatus != null)
                    {
                        lblStatus.Text = status;
                        lblStatus.CssClass = "status-pill " + GetStatusClass(status);
                        Debug.WriteLine($"Status label updated: {status}");
                    }
                    else
                    {
                        Debug.WriteLine("WARNING: lblStatus control not found");
                    }

                    // Set client name if controls exist
                    Label lblClientName = (Label)e.Item.FindControl("lblClientName");
                    if (lblClientName != null)
                    {
                        string clientName = GetClientDisplayName(row);
                        lblClientName.Text = clientName;
                        Debug.WriteLine($"Client name set: {clientName}");
                    }

                    // Format event date
                    Label lblEventDate = (Label)e.Item.FindControl("lblEventDate");
                    if (lblEventDate != null && row["EventDate"] != DBNull.Value)
                    {
                        DateTime eventDate = Convert.ToDateTime(row["EventDate"]);
                        lblEventDate.Text = eventDate.ToString("dddd, MMMM dd, yyyy");
                        Debug.WriteLine($"Event date formatted: {eventDate}");
                    }

                    // Format time
                    Label lblEventTime = (Label)e.Item.FindControl("lblEventTime");
                    if (lblEventTime != null)
                    {
                        string timeDisplay = GetTimeDisplay(row);
                        lblEventTime.Text = timeDisplay;
                        Debug.WriteLine($"Time display: {timeDisplay}");
                    }

                    // Format prices
                    Label lblPrice = (Label)e.Item.FindControl("lblPrice");
                    if (lblPrice != null)
                    {
                        string priceDisplay = GetPriceDisplay(row);
                        lblPrice.Text = priceDisplay;
                        Debug.WriteLine($"Price display: {priceDisplay}");
                    }

                    Debug.WriteLine($"Successfully bound booking: {bookingID} - {status}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"=== ERROR IN ITEM DATA BOUND ===");
                    Debug.WriteLine($"Error: {ex.Message}");
                    Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                    ScriptManager.RegisterStartupScript(this, GetType(), "itemDataBoundErrorLog",
                        $"console.error('Error in ItemDataBound: {ex.Message}');", true);
                }
            }
        }

        private string GetClientDisplayName(DataRowView row)
        {
            try
            {
                string firstName = row["ClientFirstName"]?.ToString() ?? "";
                string lastName = row["ClientLastName"]?.ToString() ?? "";

                if (!string.IsNullOrEmpty(firstName) || !string.IsNullOrEmpty(lastName))
                {
                    string fullName = $"{firstName} {lastName}".Trim();
                    Debug.WriteLine($"Client name: {fullName}");
                    return fullName;
                }

                Debug.WriteLine("Client name: Unknown Client (no first/last name found)");
                return "Unknown Client";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting client display name: {ex.Message}");
                return "Unknown Client";
            }
        }

        private string GetTimeDisplay(DataRowView row)
        {
            try
            {
                if (row["StartTime"] != DBNull.Value)
                {
                    TimeSpan startTime = TimeSpan.Parse(row["StartTime"].ToString());
                    string timeStr = startTime.ToString(@"hh\:mm");

                    if (row["EndTime"] != DBNull.Value)
                    {
                        TimeSpan endTime = TimeSpan.Parse(row["EndTime"].ToString());
                        timeStr += " - " + endTime.ToString(@"hh\:mm");
                    }
                    else if (row["Duration"] != DBNull.Value)
                    {
                        int duration = Convert.ToInt32(row["Duration"]);
                        timeStr += $" ({duration}h)";
                    }

                    Debug.WriteLine($"Time display: {timeStr}");
                    return timeStr;
                }
                else if (row["Duration"] != DBNull.Value)
                {
                    int duration = Convert.ToInt32(row["Duration"]);
                    string durationStr = $"{duration} hours";
                    Debug.WriteLine($"Duration display: {durationStr}");
                    return durationStr;
                }

                Debug.WriteLine("Time display: Time TBD (no time data available)");
                return "Time TBD";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting time display: {ex.Message}");
                return "Time TBD";
            }
        }

        private string GetPriceDisplay(DataRowView row)
        {
            try
            {
                // Show final price if available, otherwise quoted price, otherwise client budget
                if (row["FinalPrice"] != DBNull.Value)
                {
                    decimal finalPrice = Convert.ToDecimal(row["FinalPrice"]);
                    string finalPriceStr = "$" + finalPrice.ToString("N2");
                    Debug.WriteLine($"Price display: {finalPriceStr} (final)");
                    return finalPriceStr;
                }
                else if (row["QuotedPrice"] != DBNull.Value)
                {
                    decimal quotedPrice = Convert.ToDecimal(row["QuotedPrice"]);
                    string quotedPriceStr = "$" + quotedPrice.ToString("N2") + " (quoted)";
                    Debug.WriteLine($"Price display: {quotedPriceStr}");
                    return quotedPriceStr;
                }
                else if (row["ClientBudget"] != DBNull.Value)
                {
                    decimal clientBudget = Convert.ToDecimal(row["ClientBudget"]);
                    string budgetStr = "$" + clientBudget.ToString("N2") + " (budget)";
                    Debug.WriteLine($"Price display: {budgetStr}");
                    return budgetStr;
                }

                Debug.WriteLine("Price display: Price TBD (no price data available)");
                return "Price TBD";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting price display: {ex.Message}");
                return "Price TBD";
            }
        }

        private string GetStatusClass(string status)
        {
            string statusClass;
            switch (status.ToLower())
            {
                case "pending":
                    statusClass = "status-pending";
                    break;
                case "confirmed":
                    statusClass = "status-confirmed";
                    break;
                case "completed":
                    statusClass = "status-completed";
                    break;
                case "cancelled":
                    statusClass = "status-cancelled";
                    break;
                default:
                    statusClass = "status-pending";
                    break;
            }

            Debug.WriteLine($"Status class for '{status}': {statusClass}");
            return statusClass;
        }

        private void ShowErrorMessage(string message)
        {
            Debug.WriteLine($"=== SHOWING ERROR MESSAGE ===");
            Debug.WriteLine($"Error message: {message}");

            ScriptManager.RegisterStartupScript(this, GetType(), "showErrorLog",
                $"console.error('Error: {message}');", true);
        }

        // Method to refresh bookings (can be called from button click)
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("=== MANUAL REFRESH TRIGGERED ===");
                ScriptManager.RegisterStartupScript(this, GetType(), "refreshClickLog",
                    "console.log('Manual refresh button clicked');", true);

                LoadPhotographerBookings();
                Debug.WriteLine("Bookings refreshed manually");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error refreshing bookings: {ex.Message}");
                ScriptManager.RegisterStartupScript(this, GetType(), "refreshErrorLog",
                    $"console.error('Error refreshing bookings: {ex.Message}');", true);
                ShowErrorMessage("Error refreshing bookings: " + ex.Message);
            }
        }

        // Method to handle booking action buttons if needed
        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int bookingID = Convert.ToInt32(e.CommandArgument);
                Debug.WriteLine($"=== REPEATER ITEM COMMAND ===");
                Debug.WriteLine($"Command: {e.CommandName}, BookingID: {bookingID}");

                ScriptManager.RegisterStartupScript(this, GetType(), "itemCommandLog",
                    $"console.log('Processing command: {e.CommandName} for BookingID: {bookingID}');", true);

                switch (e.CommandName)
                {
                    case "ViewDetails":
                        Debug.WriteLine($"Redirecting to booking details for ID: {bookingID}");
                        Response.Redirect($"~/Photographer/BookingDetails.aspx?id={bookingID}", false);
                        break;
                    case "MarkCompleted":
                        Debug.WriteLine($"Marking booking {bookingID} as completed");
                        MarkBookingCompleted(bookingID);
                        break;
                    case "ContactClient":
                        Debug.WriteLine($"Contacting client for booking {bookingID}");
                        ContactClient(bookingID);
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== ERROR IN ITEM COMMAND ===");
                Debug.WriteLine($"Error: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                ScriptManager.RegisterStartupScript(this, GetType(), "itemCommandErrorLog",
                    $"console.error('Error in ItemCommand: {ex.Message}');", true);

                ShowErrorMessage("Error processing request: " + ex.Message);
            }
        }

        private void MarkBookingCompleted(int bookingID)
        {
            try
            {
                Debug.WriteLine($"=== MARKING BOOKING COMPLETED ===");
                Debug.WriteLine($"BookingID: {bookingID}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE Bookings 
                        SET Status = 'Completed', 
                            CompletedAt = GETDATE() 
                        WHERE BookingID = @BookingID 
                        AND PhotographerID = @PhotographerID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@PhotographerID", GetCurrentPhotographerID());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Debug.WriteLine($"Booking {bookingID} marked as completed successfully");
                            ScriptManager.RegisterStartupScript(this, GetType(), "markCompletedSuccessLog",
                                $"console.log('Booking {bookingID} marked as completed successfully');", true);
                            LoadPhotographerBookings(); // Refresh the list
                        }
                        else
                        {
                            Debug.WriteLine($"No rows affected when marking booking {bookingID} as completed");
                            ScriptManager.RegisterStartupScript(this, GetType(), "markCompletedFailLog",
                                $"console.warn('No rows affected when marking booking {bookingID} as completed');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== ERROR MARKING BOOKING COMPLETED ===");
                Debug.WriteLine($"Error: {ex.Message}");
                ScriptManager.RegisterStartupScript(this, GetType(), "markCompletedErrorLog",
                    $"console.error('Error marking booking completed: {ex.Message}');", true);
                ShowErrorMessage("Error updating booking status: " + ex.Message);
            }
        }

        private void ContactClient(int bookingID)
        {
            try
            {
                Debug.WriteLine($"=== CONTACTING CLIENT ===");
                Debug.WriteLine($"BookingID: {bookingID}");

                // Get client ID from booking
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ClientID FROM Bookings WHERE BookingID = @BookingID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int clientID = Convert.ToInt32(result);
                            Debug.WriteLine($"Found ClientID: {clientID}, redirecting to messages");
                            ScriptManager.RegisterStartupScript(this, GetType(), "contactClientLog",
                                $"console.log('Redirecting to messages for ClientID: {clientID}');", true);
                            Response.Redirect($"~/Photographer/Messages.aspx?clientId={clientID}", false);
                        }
                        else
                        {
                            Debug.WriteLine($"No ClientID found for BookingID: {bookingID}");
                            ScriptManager.RegisterStartupScript(this, GetType(), "contactClientNotFoundLog",
                                $"console.warn('No ClientID found for BookingID: {bookingID}');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== ERROR CONTACTING CLIENT ===");
                Debug.WriteLine($"Error: {ex.Message}");
                ScriptManager.RegisterStartupScript(this, GetType(), "contactClientErrorLog",
                    $"console.error('Error contacting client: {ex.Message}');", true);
                ShowErrorMessage("Error opening message: " + ex.Message);
            }
        }
    }
}