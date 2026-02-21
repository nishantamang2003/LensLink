// COMPLETE FIXED C# CODE for PhotographerSite.master.cs

using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Linq;

namespace LensLink_2.Photographer
{
    public partial class PhotographerSite : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Ensure status is properly initialized
                if (Session["PhotographerAvailability"] == null)
                {
                    Session["PhotographerAvailability"] = "Available";
                }
            }

            try
            {
                Debug.WriteLine("=== PHOTOGRAPHER MASTER PAGE LOAD ===");

                // Check if user is logged in
                if (!Login.IsUserLoggedIn())
                {
                    Debug.WriteLine("User not logged in - redirecting to login page");
                    Response.Redirect("~/Login.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                // Verify user type
                string userType = Login.GetCurrentUserType();
                Debug.WriteLine($"Current user type: {userType}");

                if (string.IsNullOrEmpty(userType) || userType.ToLower() != "photographer")
                {
                    Debug.WriteLine($"Invalid user type '{userType}' - redirecting to login");
                    Response.Redirect("~/Login.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (!IsPostBack)
                {
                    Debug.WriteLine("First page load - loading user information");
                    LoadPhotographerInfo();
                    LoadNotificationCounts();
                }
                else
                {
                    Debug.WriteLine("PostBack - updating display from session");
                    UpdateDisplayFromSession();
                }

                Debug.WriteLine("Master page load completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in Master Page_Load: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private void LoadPhotographerInfo()
        {
            try
            {
                Debug.WriteLine("=== LOADING PHOTOGRAPHER INFO ===");

                int userID = Login.GetCurrentUserID();
                Debug.WriteLine($"Loading info for UserID: {userID}");

                if (userID == 0)
                {
                    Debug.WriteLine("Invalid UserID - setting default info");
                    SetDefaultUserInfo();
                    return;
                }

                // Get basic user info from session (this comes from login)
                string userFirstName = Session["UserFirstName"]?.ToString() ?? "";
                string userLastName = Session["UserLastName"]?.ToString() ?? "";
                string userEmail = Session["UserEmail"]?.ToString() ?? "";

                Debug.WriteLine($"Session user info - Name: {userFirstName} {userLastName}, Email: {userEmail}");

                // Try to get photographer-specific profile info
                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    Debug.WriteLine("Database connection opened");

                    // Check if photographer profile exists in PhotographerProfiles table
                    string checkProfileQuery = "SELECT COUNT(*) FROM PhotographerProfiles WHERE UserID = @UserID";
                    using (SqlCommand checkCmd = new SqlCommand(checkProfileQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@UserID", userID);
                        int profileCount = (int)checkCmd.ExecuteScalar();

                        Debug.WriteLine($"Photographer profile exists: {profileCount > 0}");

                        // If no photographer profile exists, create a basic one
                        if (profileCount == 0)
                        {
                            Debug.WriteLine("Creating basic photographer profile");
                            CreateBasicPhotographerProfile(conn, userID, userFirstName, userLastName, userEmail);
                        }
                    }

                    // Now get photographer profile info
                    string query = @"
    SELECT 
        FirstName, 
        LastName, 
        BusinessName, 
        AverageRating, 
        AvailabilityStatus
    FROM PhotographerProfiles 
    WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Debug.WriteLine("Photographer profile found - loading data");

                                string firstName = reader["FirstName"]?.ToString() ?? userFirstName;
                                string lastName = reader["LastName"]?.ToString() ?? userLastName;
                                string businessName = reader["BusinessName"]?.ToString() ?? "";
                                decimal rating = Convert.ToDecimal(reader["AverageRating"] ?? 0);
                                string availabilityStatus = reader["AvailabilityStatus"]?.ToString() ?? "Available";

                                Debug.WriteLine($"Profile data - Name: {firstName} {lastName}, Business: {businessName}, Rating: {rating}, Status: {availabilityStatus}");

                                // Determine display name
                                string displayName = !string.IsNullOrEmpty(businessName) ? businessName : $"{firstName} {lastName}".Trim();
                                if (string.IsNullOrEmpty(displayName.Trim()))
                                {
                                    displayName = userEmail.Split('@')[0]; // Use email prefix as fallback
                                }

                                // Generate initials
                                string initials = GenerateInitials(firstName, lastName, businessName);

                                // Update UI
                                lblUserName.Text = displayName;
                                lblUserInitials.Text = initials;
                                lblRating.Text = rating.ToString("F1");

                                // Set availability status properly
                                SetAvailabilityStatus(availabilityStatus);

                                // Store in session for future use
                                Session["PhotographerDisplayName"] = displayName;
                                Session["PhotographerInitials"] = initials;
                                Session["PhotographerRating"] = rating.ToString("F1");
                                Session["PhotographerAvailability"] = availabilityStatus;
                                Session["PhotographerBusinessName"] = businessName;

                                Debug.WriteLine($"UI updated - Display: {displayName}, Initials: {initials}, Rating: {rating:F1}, Status: {availabilityStatus}");
                            }
                            else
                            {
                                Debug.WriteLine("No photographer profile found - using default info");
                                SetDefaultUserInfo();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading photographer info: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                SetDefaultUserInfo();
            }
        }

        private void SetAvailabilityStatus(string status)
        {
            try
            {
                Debug.WriteLine($"Setting availability status to: {status}");

                // Ensure status is valid
                if (string.IsNullOrEmpty(status) || !new[] { "Available", "Busy", "Offline" }.Contains(status))
                {
                    status = "Available";
                }

                // Set dropdown value
                ddlAvailabilityStatus.SelectedValue = status;

                // Update the label
                lblAvailability.Text = status;
                lblAvailability.CssClass = "photographer-status";

                switch (status.ToLower())
                {
                    case "available":
                        lblAvailability.CssClass += " status-available";
                        break;
                    case "busy":
                        lblAvailability.CssClass += " status-busy";
                        break;
                    case "offline":
                        lblAvailability.CssClass += " status-offline";
                        break;
                }

                // Store in session
                Session["PhotographerAvailability"] = status;

                Debug.WriteLine($"Availability status set to: {status}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error setting availability status: {ex.Message}");
            }
        }

        private void CreateBasicPhotographerProfile(SqlConnection conn, int userID, string firstName, string lastName, string email)
        {
            try
            {
                string insertQuery = @"
            INSERT INTO PhotographerProfiles 
            (UserID, FirstName, LastName, Email, AvailabilityStatus, CreatedAt)
            VALUES 
            (@UserID, @FirstName, @LastName, @Email, 'Available', GETDATE())";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@FirstName", firstName ?? "");
                    cmd.Parameters.AddWithValue("@LastName", lastName ?? "");
                    cmd.Parameters.AddWithValue("@Email", email ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error creating profile: {ex.Message}");
            }
        }

        private string GenerateInitials(string firstName, string lastName, string businessName)
        {
            string initials = "";

            // If business name exists, use first two letters
            if (!string.IsNullOrEmpty(businessName))
            {
                businessName = businessName.Trim();
                if (businessName.Length >= 2)
                {
                    initials = businessName.Substring(0, 2).ToUpper();
                }
                else if (businessName.Length == 1)
                {
                    initials = businessName.ToUpper() + "P";
                }
            }

            // If no business name or initials, use first and last name
            if (string.IsNullOrEmpty(initials))
            {
                if (!string.IsNullOrEmpty(firstName)) initials += firstName[0];
                if (!string.IsNullOrEmpty(lastName)) initials += lastName[0];
            }

            // Default fallback
            if (string.IsNullOrEmpty(initials))
            {
                initials = "PH"; // Photographer
            }

            Debug.WriteLine($"Generated initials: {initials}");
            return initials.ToUpper();
        }

        private void UpdateDisplayFromSession()
        {
            try
            {
                Debug.WriteLine("=== UpdateDisplayFromSession START ===");

                string displayName = Session["PhotographerDisplayName"]?.ToString();
                string initials = Session["PhotographerInitials"]?.ToString();
                string rating = Session["PhotographerRating"]?.ToString();
                string availability = Session["PhotographerAvailability"]?.ToString();

                Debug.WriteLine($"SESSION DATA: Name='{displayName}', Initials='{initials}', Rating='{rating}', Availability='{availability}'");

                if (!string.IsNullOrEmpty(displayName))
                {
                    lblUserName.Text = displayName;
                    lblUserInitials.Text = initials ?? "PH";
                    lblRating.Text = rating ?? "0.0";

                    // Use the method to set availability status
                    if (!string.IsNullOrEmpty(availability))
                    {
                        Debug.WriteLine($"CALLING SetAvailabilityStatus with: '{availability}'");
                        SetAvailabilityStatus(availability);
                    }
                    else
                    {
                        Debug.WriteLine("No availability in session, defaulting to Available");
                        SetAvailabilityStatus("Available");
                    }

                    Debug.WriteLine($"Display updated from session - Name: {displayName}, Initials: {initials}, Status: {availability}");
                }
                else
                {
                    Debug.WriteLine("No session data found - loading from database");
                    LoadPhotographerInfo();
                }

                Debug.WriteLine("=== UpdateDisplayFromSession END ===");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error updating display from session: {ex.Message}");
                LoadPhotographerInfo();
            }
        }

        private void UpdateAvailabilityDisplay(string status)
        {
            try
            {
                Debug.WriteLine($"=== UpdateAvailabilityDisplay START ===");
                Debug.WriteLine($"INPUT: status = '{status}'");

                // Ensure status is valid
                if (string.IsNullOrEmpty(status))
                {
                    status = "Available";
                    Debug.WriteLine($"STATUS: Was empty, set to '{status}'");
                }

                // Check if label exists
                if (lblAvailability == null)
                {
                    Debug.WriteLine("ERROR: lblAvailability is NULL!");
                    return;
                }

                Debug.WriteLine($"LABEL: Found label, current text = '{lblAvailability.Text}', current class = '{lblAvailability.CssClass}'");

                // Update the label text
                lblAvailability.Text = status;
                Debug.WriteLine($"LABEL: Set text to '{status}'");

                // Reset classes and apply correct one
                lblAvailability.CssClass = "photographer-status"; // Base class
                Debug.WriteLine($"LABEL: Reset to base class 'photographer-status'");

                switch (status.ToLower())
                {
                    case "available":
                        lblAvailability.CssClass += " status-available";
                        break;
                    case "busy":
                        lblAvailability.CssClass += " status-busy";
                        break;
                    case "offline":
                        lblAvailability.CssClass += " status-offline";
                        break;
                    default:
                        lblAvailability.CssClass += " status-available";
                        break;
                }

                Debug.WriteLine($"LABEL: Final class = '{lblAvailability.CssClass}'");

                // Force update
                lblAvailability.DataBind();
                Debug.WriteLine($"LABEL: DataBind() called");

                Debug.WriteLine($"=== UpdateAvailabilityDisplay END: SUCCESS ===");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== UpdateAvailabilityDisplay ERROR ===");
                Debug.WriteLine($"Error: {ex.Message}");

                // Fallback
                try
                {
                    if (lblAvailability != null)
                    {
                        lblAvailability.Text = "Available";
                        lblAvailability.CssClass = "photographer-status status-available";
                    }
                }
                catch (Exception fallbackEx)
                {
                    Debug.WriteLine($"Even fallback failed: {fallbackEx.Message}");
                }
            }
        }

        private void SetDefaultUserInfo()
        {
            try
            {
                Debug.WriteLine("Setting default user info");

                // Try to use session user info as fallback
                string firstName = Session["UserFirstName"]?.ToString() ?? "";
                string lastName = Session["UserLastName"]?.ToString() ?? "";
                string email = Session["UserEmail"]?.ToString() ?? "";

                string displayName = $"{firstName} {lastName}".Trim();
                if (string.IsNullOrEmpty(displayName) && !string.IsNullOrEmpty(email))
                {
                    displayName = email.Split('@')[0];
                }
                if (string.IsNullOrEmpty(displayName))
                {
                    displayName = "Photographer";
                }

                string initials = GenerateInitials(firstName, lastName, "");
                if (string.IsNullOrEmpty(initials))
                {
                    initials = "PH";
                }

                lblUserName.Text = displayName;
                lblUserInitials.Text = initials;
                lblRating.Text = "0.0";

                // Set availability status
                SetAvailabilityStatus("Available");

                // Store in session
                Session["PhotographerDisplayName"] = displayName;
                Session["PhotographerInitials"] = initials;
                Session["PhotographerRating"] = "0.0";
                Session["PhotographerAvailability"] = "Available";

                Debug.WriteLine($"Default info set - Name: {displayName}, Initials: {initials}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error setting default user info: {ex.Message}");
                lblUserName.Text = "Photographer";
                lblUserInitials.Text = "PH";
                lblRating.Text = "0.0";
            }
        }

        private void LoadNotificationCounts()
        {
            try
            {
                Debug.WriteLine("Loading notification counts");

                int userID = Login.GetCurrentUserID();

                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get pending booking requests count (if you have this table)
                    try
                    {
                        string bookingQuery = @"
                            SELECT COUNT(*) 
                            FROM BookingRequests 
                            WHERE PhotographerID = @UserID AND Status = 'Pending'";

                        using (SqlCommand cmd = new SqlCommand(bookingQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userID);
                            int bookingCount = (int)cmd.ExecuteScalar();

                            if (bookingCount > 0)
                            {
                                lblBookingCount.Text = bookingCount.ToString();
                                lblBookingCount.Visible = true;
                            }
                            else
                            {
                                lblBookingCount.Visible = false;
                            }

                            Debug.WriteLine($"Booking requests count: {bookingCount}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"BookingRequests table may not exist: {ex.Message}");
                        lblBookingCount.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading notification counts: {ex.Message}");
            }
        }

        // COMPLETE REPLACEMENT for your ddlAvailabilityStatus_SelectedIndexChanged method

        // UPDATE your ddlAvailabilityStatus_SelectedIndexChanged method:

        protected void ddlAvailabilityStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("=== DROPDOWN CHANGED EVENT START ===");

                string selectedStatus = ddlAvailabilityStatus.SelectedValue;
                Debug.WriteLine($"Selected status: '{selectedStatus}'");

                // Validate status
                if (string.IsNullOrEmpty(selectedStatus) || !new[] { "Available", "Busy", "Offline" }.Contains(selectedStatus))
                {
                    Debug.WriteLine($"Invalid status '{selectedStatus}', defaulting to Available");
                    selectedStatus = "Available";
                    ddlAvailabilityStatus.SelectedValue = selectedStatus;
                }

                // Update the label
                lblAvailability.Text = selectedStatus;
                lblAvailability.CssClass = "photographer-status";

                switch (selectedStatus.ToLower())
                {
                    case "available":
                        lblAvailability.CssClass += " status-available";
                        break;
                    case "busy":
                        lblAvailability.CssClass += " status-busy";
                        break;
                    case "offline":
                        lblAvailability.CssClass += " status-offline";
                        break;
                }

                Debug.WriteLine($"Label updated: text='{lblAvailability.Text}', class='{lblAvailability.CssClass}'");

                // Update session
                Session["PhotographerAvailability"] = selectedStatus;

                // Update database - FIXED VERSION
                try
                {
                    int userID = Login.GetCurrentUserID();
                    Debug.WriteLine($"Updating database for UserID: {userID}");

                    string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;
                    Debug.WriteLine($"Connection string: {(!string.IsNullOrEmpty(connectionString) ? "Found" : "Missing")}");

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        Debug.WriteLine("Database connection opened successfully");

                        // Check if profile exists
                        string checkQuery = "SELECT COUNT(*) FROM PhotographerProfiles WHERE UserID = @UserID";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@UserID", userID);
                            int count = (int)checkCmd.ExecuteScalar();
                            Debug.WriteLine($"Profile exists count: {count}");

                            if (count == 0)
                            {
                                // Create basic profile if it doesn't exist
                                Debug.WriteLine("Creating new photographer profile");
                                string insertQuery = @"
                            INSERT INTO PhotographerProfiles (UserID, FirstName, LastName, Email, AvailabilityStatus, CreatedAt) 
                            VALUES (@UserID, @FirstName, @LastName, @Email, @Status, GETDATE())";

                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@UserID", userID);
                                    insertCmd.Parameters.AddWithValue("@FirstName", Session["UserFirstName"]?.ToString() ?? "");
                                    insertCmd.Parameters.AddWithValue("@LastName", Session["UserLastName"]?.ToString() ?? "");
                                    insertCmd.Parameters.AddWithValue("@Email", Session["UserEmail"]?.ToString() ?? "");
                                    insertCmd.Parameters.AddWithValue("@Status", selectedStatus);

                                    int rowsInserted = insertCmd.ExecuteNonQuery();
                                    Debug.WriteLine($"Inserted {rowsInserted} rows into database");
                                }
                            }
                            else
                            {
                                // Update existing profile
                                Debug.WriteLine("Updating existing photographer profile");
                                string updateQuery = "UPDATE PhotographerProfiles SET AvailabilityStatus = @Status WHERE UserID = @UserID";

                                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@Status", selectedStatus);
                                    updateCmd.Parameters.AddWithValue("@UserID", userID);

                                    int rowsAffected = updateCmd.ExecuteNonQuery();
                                    Debug.WriteLine($"Updated {rowsAffected} rows in database");

                                    // Verify the update worked
                                    if (rowsAffected == 0)
                                    {
                                        Debug.WriteLine("WARNING: No rows were affected by the update");
                                    }
                                }
                            }
                        }

                        // Verify the update was successful
                        string verifyQuery = "SELECT AvailabilityStatus FROM PhotographerProfiles WHERE UserID = @UserID";
                        using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                        {
                            verifyCmd.Parameters.AddWithValue("@UserID", userID);
                            string dbStatus = verifyCmd.ExecuteScalar()?.ToString();
                            Debug.WriteLine($"Database status after update: '{dbStatus}'");

                            if (dbStatus != selectedStatus)
                            {
                                Debug.WriteLine($"ERROR: Database status '{dbStatus}' doesn't match selected status '{selectedStatus}'");
                            }
                        }
                    }
                }
                catch (Exception dbEx)
                {
                    Debug.WriteLine($"Database update failed: {dbEx.Message}");
                    Debug.WriteLine($"Stack trace: {dbEx.StackTrace}");

                    // Log inner exception if it exists
                    if (dbEx.InnerException != null)
                    {
                        Debug.WriteLine($"Inner exception: {dbEx.InnerException.Message}");
                    }
                }

                // Force UpdatePanel refresh
                if (updatePanelStatus != null)
                {
                    updatePanelStatus.Update();
                }

                Debug.WriteLine($"=== DROPDOWN CHANGED EVENT COMPLETED: {selectedStatus} ===");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in dropdown change event: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("=== LOGOUT INITIATED ===");

                Debug.WriteLine("Clearing session data");
                Session.Clear();
                Session.Abandon();

                Debug.WriteLine("Redirecting to login page");
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();

                Debug.WriteLine("Logout completed");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Logout failed: {ex.Message}");
                // Force redirect even if there's an error
                try
                {
                    Response.Redirect("~/Login.aspx", true);
                }
                catch
                {
                    // If all else fails, at least clear the session
                    Session.Clear();
                }
            }
        }

        // Public method to refresh user info (can be called from child pages)
        public void RefreshPhotographerInfo()
        {
            try
            {
                Debug.WriteLine("Refreshing photographer info from child page");
                LoadPhotographerInfo();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error refreshing photographer info: {ex.Message}");
            }
        }

        // Public method to update status from child pages
        public void UpdatePhotographerStatus(string newStatus)
        {
            try
            {
                Debug.WriteLine($"=== UpdatePhotographerStatus CALLED ===");
                Debug.WriteLine($"INPUT: newStatus = '{newStatus}'");

                // Validate
                if (string.IsNullOrEmpty(newStatus) || !new[] { "Available", "Busy", "Offline" }.Contains(newStatus))
                {
                    Debug.WriteLine($"VALIDATION: Invalid status '{newStatus}', defaulting to Available");
                    newStatus = "Available";
                }

                Debug.WriteLine($"VALIDATION: Using status '{newStatus}'");

                // Check dropdown exists
                if (ddlAvailabilityStatus == null)
                {
                    Debug.WriteLine("ERROR: ddlAvailabilityStatus is NULL in UpdatePhotographerStatus!");
                    return;
                }

                // Update dropdown
                ddlAvailabilityStatus.SelectedValue = newStatus;
                Debug.WriteLine($"DROPDOWN: Set SelectedValue to '{newStatus}', current SelectedValue = '{ddlAvailabilityStatus.SelectedValue}'");

                // Check label exists
                if (lblAvailability == null)
                {
                    Debug.WriteLine("ERROR: lblAvailability is NULL in UpdatePhotographerStatus!");
                    return;
                }

                // Update label
                lblAvailability.Text = newStatus;
                lblAvailability.CssClass = "photographer-status";

                switch (newStatus.ToLower())
                {
                    case "available":
                        lblAvailability.CssClass += " status-available";
                        break;
                    case "busy":
                        lblAvailability.CssClass += " status-busy";
                        break;
                    case "offline":
                        lblAvailability.CssClass += " status-offline";
                        break;
                }

                Debug.WriteLine($"LABEL: Set text to '{newStatus}', class to '{lblAvailability.CssClass}'");

                // Update session
                Session["PhotographerAvailability"] = newStatus;
                Debug.WriteLine($"SESSION: Updated to '{newStatus}'");

                // Check if UpdatePanel exists and force refresh
                if (updatePanelStatus != null)
                {
                    updatePanelStatus.Update();
                    Debug.WriteLine("UPDATEPANEL: Forced update");
                }
                else
                {
                    Debug.WriteLine("WARNING: updatePanelStatus is NULL");
                }

                // Database update (optional)
                try
                {
                    int userID = Login.GetCurrentUserID();
                    string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                    Debug.WriteLine($"DATABASE: Attempting update for UserID {userID}");

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string updateQuery = "UPDATE PhotographerProfiles SET AvailabilityStatus = @Status WHERE UserID = @UserID";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Status", newStatus);
                            cmd.Parameters.AddWithValue("@UserID", userID);
                            int rows = cmd.ExecuteNonQuery();
                            Debug.WriteLine($"DATABASE: {rows} rows updated");
                        }
                    }
                }
                catch (Exception dbEx)
                {
                    Debug.WriteLine($"DATABASE: Update failed: {dbEx.Message}");
                }

                // Client-side notification
                string finalScript = $@"
                    console.log('=== UpdatePhotographerStatus COMPLETED ===');
                    console.log('Final status: {newStatus}');
                    setTimeout(function() {{
                        var dropdown = document.getElementById('{ddlAvailabilityStatus.ClientID}');
                        var label = document.getElementById('{lblAvailability.ClientID}');
                        if (dropdown) console.log('Final dropdown value: ' + dropdown.value);
                        if (label) console.log('Final label text: ' + label.textContent);
                    }}, 150);
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "updateComplete", finalScript, true);

                Debug.WriteLine($"=== UpdatePhotographerStatus COMPLETED: {newStatus} ===");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== UpdatePhotographerStatus ERROR ===");
                Debug.WriteLine($"Error: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}