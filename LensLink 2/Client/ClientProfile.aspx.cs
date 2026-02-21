using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Diagnostics;

namespace LensLink_2.Client
{
    public partial class ClientProfile : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadStart",
                    "console.log('=== CLIENT PROFILE PAGE LOAD STARTED ===');", true);

                Debug.WriteLine("ClientProfile: Page_Load started");

                // Check connection string
                if (string.IsNullOrEmpty(connectionString))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "connectionStringError",
                        "console.error('Connection string is null or empty');", true);
                    ShowAlert("Database configuration error. Please contact administrator.", "error");
                    return;
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "connectionStringOk",
                    "console.log('Connection string found');", true);

                if (!Login.IsUserLoggedIn())
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "notLoggedIn",
                        "console.error('User not logged in, redirecting to login page');", true);
                    Debug.WriteLine("ClientProfile: User not logged in, redirecting to login page");
                    Response.Redirect("~/User/Index.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                int currentUserId = Login.GetCurrentUserID();
                string userType = Login.GetCurrentUserType();

                ScriptManager.RegisterStartupScript(this, GetType(), "userInfo",
                    $"console.log('Current User ID: {currentUserId}, User Type: {userType}');", true);
                Debug.WriteLine($"ClientProfile: User ID: {currentUserId}, User type: {userType}");

                if (userType.ToLower() != "client")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "accessDenied",
                        $"console.error('Access denied. User type {userType} is not client');", true);
                    Debug.WriteLine($"ClientProfile: Access denied. User type '{userType}' is not 'client'");
                    ShowAlert("Access denied. This page is for clients only.", "error");
                    Response.Redirect("~/User/Index.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (!IsPostBack)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "firstLoad",
                        "console.log('First page load, loading user data');", true);
                    Debug.WriteLine("ClientProfile: First page load, loading user data");
                    LoadUserData();
                    LoadClientStatistics();
                    PopulateEditForm(); // Load data into the edit form
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "postBack",
                        "console.log('PostBack detected');", true);
                    Debug.WriteLine("ClientProfile: PostBack detected");
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "pageLoadError",
                    $"console.error('Page_Load Error: {errorMsg}');", true);
                Debug.WriteLine($"ClientProfile: Error in Page_Load: {ex.Message}");
                Debug.WriteLine($"ClientProfile: Stack trace: {ex.StackTrace}");
                ShowAlert("An error occurred while loading the page. Please try again.", "error");
            }
        }

        private void LoadUserData()
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "loadUserDataStart",
                    "console.log('=== LOADING USER DATA STARTED ===');", true);
                Debug.WriteLine("ClientProfile: LoadUserData started");

                int userId = Login.GetCurrentUserID();
                ScriptManager.RegisterStartupScript(this, GetType(), "userIdLog",
                    $"console.log('Loading data for user ID: {userId}');", true);
                Debug.WriteLine($"ClientProfile: Loading data for user ID: {userId}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "connectionAttempt",
                        "console.log('Attempting database connection...');", true);

                    conn.Open();
                    ScriptManager.RegisterStartupScript(this, GetType(), "connectionSuccess",
                        "console.log('Database connection opened successfully');", true);
                    Debug.WriteLine("ClientProfile: Database connection opened");

                    // Load user data from Users table
                    string userQuery = @"
                        SELECT UserID, Email, FirstName, LastName, UserType, 
                               CreatedAt, LastLoginAt, IsActive, IsEmailVerified
                        FROM Users 
                        WHERE UserID = @UserID";

                    ScriptManager.RegisterStartupScript(this, GetType(), "userQueryLog",
                        $"console.log('Executing user query for UserID: {userId}');", true);

                    using (SqlCommand cmd = new SqlCommand(userQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "userDataFound",
                                    "console.log('User data found, populating controls');", true);
                                Debug.WriteLine("ClientProfile: User data found, populating controls");

                                string firstName = reader["FirstName"]?.ToString() ?? "";
                                string lastName = reader["LastName"]?.ToString() ?? "";
                                string email = reader["Email"]?.ToString() ?? "";

                                ScriptManager.RegisterStartupScript(this, GetType(), "userDataDetails",
                                    $"console.log('User: {firstName} {lastName}, Email: {email}');", true);

                                lblUserName.Text = $"{firstName} {lastName}";
                                lblFullName.Text = $"{firstName} {lastName}";
                                lblEmail.Text = email;
                                lblUserType.Text = reader["UserType"]?.ToString() ?? "";

                                if (reader["CreatedAt"] != DBNull.Value)
                                {
                                    DateTime createdAt = Convert.ToDateTime(reader["CreatedAt"]);
                                    lblMemberSince.Text = createdAt.ToString("MMMM dd, yyyy");
                                }

                                if (reader["LastLoginAt"] != DBNull.Value)
                                {
                                    DateTime lastLogin = Convert.ToDateTime(reader["LastLoginAt"]);
                                    lblLastLogin.Text = lastLogin.ToString("MMMM dd, yyyy hh:mm tt");
                                }

                                bool isActive = reader["IsActive"] != DBNull.Value ? Convert.ToBoolean(reader["IsActive"]) : false;
                                bool isEmailVerified = reader["IsEmailVerified"] != DBNull.Value ? Convert.ToBoolean(reader["IsEmailVerified"]) : false;

                                string status = isActive ? "Active" : "Inactive";
                                if (isActive && !isEmailVerified)
                                {
                                    status += " (Email not verified)";
                                }
                                lblAccountStatus.Text = status;

                                ScriptManager.RegisterStartupScript(this, GetType(), "userDataSuccess",
                                    $"console.log('User data loaded successfully for {firstName} {lastName}');", true);
                                Debug.WriteLine($"ClientProfile: User data loaded successfully for {firstName} {lastName}");
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "noUserData",
                                    "console.error('No user data found in database');", true);
                                Debug.WriteLine("ClientProfile: No user data found in database");
                                ShowAlert("User data not found.", "error");
                                return;
                            }
                        }
                    }

                    // Load client profile data from ClientProfiles table
                    LoadClientProfileInfo(conn, userId);
                }
            }
            catch (SqlException sqlEx)
            {
                string sqlError = sqlEx.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "sqlError",
                    $"console.error('SQL Error in LoadUserData: {sqlError}');", true);
                Debug.WriteLine($"ClientProfile: SQL Error in LoadUserData: {sqlEx.Message}");
                ShowAlert("Database error occurred while loading user data.", "error");
            }
            catch (Exception ex)
            {
                string generalError = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "generalError",
                    $"console.error('General error in LoadUserData: {generalError}');", true);
                Debug.WriteLine($"ClientProfile: General error in LoadUserData: {ex.Message}");
                ShowAlert("An error occurred while loading user data.", "error");
            }
        }

        private void LoadClientProfileInfo(SqlConnection conn, int userId)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "loadClientProfileStart",
                    "console.log('=== LOADING CLIENT PROFILE INFO STARTED ===');", true);
                Debug.WriteLine("ClientProfile: LoadClientProfileInfo started");

                string clientQuery = @"
                    SELECT ClientID, FirstName, LastName, CompanyName, 
                           Address, City, State, ZipCode, Bio, Email
                    FROM ClientProfiles 
                    WHERE UserID = @UserID";

                ScriptManager.RegisterStartupScript(this, GetType(), "clientProfileQuery",
                    $"console.log('Executing client profile query for UserID: {userId}');", true);

                using (SqlCommand cmd = new SqlCommand(clientQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "clientProfileFound",
                                "console.log('Client profile data found');", true);
                            Debug.WriteLine("ClientProfile: Client profile data found");

                            // Show client profile section
                            pnlCompanyInfo.Visible = true;

                            // Update the full name if available from client profile
                            string clientFirstName = reader["FirstName"]?.ToString() ?? "";
                            string clientLastName = reader["LastName"]?.ToString() ?? "";

                            if (!string.IsNullOrEmpty(clientFirstName) && !string.IsNullOrEmpty(clientLastName))
                            {
                                lblUserName.Text = $"{clientFirstName} {clientLastName}";
                                lblFullName.Text = $"{clientFirstName} {clientLastName}";

                                ScriptManager.RegisterStartupScript(this, GetType(), "clientNameUpdate",
                                    $"console.log('Updated name from client profile: {clientFirstName} {clientLastName}');", true);
                            }

                            // Company info
                            string companyName = reader["CompanyName"]?.ToString() ?? "Not specified";
                            string address = reader["Address"]?.ToString() ?? "Not specified";
                            string city = reader["City"]?.ToString() ?? "Not specified";
                            string state = reader["State"]?.ToString() ?? "Not specified";
                            string zipCode = reader["ZipCode"]?.ToString() ?? "Not specified";

                            lblCompanyName.Text = companyName;
                            lblAddress.Text = address;
                            lblCity.Text = city;
                            lblProvince.Text = state;
                            lblPostalCode.Text = zipCode;

                            // Set phone to "Not specified" since it's not in ClientProfiles table
                            if (lblPhone != null)
                            {
                                lblPhone.Text = "Not specified";
                            }

                            // If client has a separate email in profile, show it
                            string clientEmail = reader["Email"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(clientEmail))
                            {
                                lblEmail.Text = clientEmail;
                                ScriptManager.RegisterStartupScript(this, GetType(), "clientEmailUpdate",
                                    $"console.log('Updated email from client profile: {clientEmail}');", true);
                            }

                            ScriptManager.RegisterStartupScript(this, GetType(), "clientProfileSuccess",
                                "console.log('Client profile data loaded successfully');", true);
                            Debug.WriteLine("ClientProfile: Client profile data loaded successfully");
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "noClientProfile",
                                "console.warn('No client profile data found - profile incomplete');", true);
                            Debug.WriteLine("ClientProfile: No client profile data found");
                            pnlCompanyInfo.Visible = false;

                            // Set default phone if no client profile
                            if (lblPhone != null)
                            {
                                lblPhone.Text = "Not specified";
                            }

                            // Show message to complete profile
                            ShowAlert("Please complete your client profile for better experience.", "info");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string clientError = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "clientProfileError",
                    $"console.error('Error loading client profile info: {clientError}');", true);
                Debug.WriteLine($"ClientProfile: Error loading client profile info: {ex.Message}");
                pnlCompanyInfo.Visible = false;

                // Set default phone on error
                if (lblPhone != null)
                {
                    lblPhone.Text = "Not specified";
                }
            }
        }

        private void PopulateEditForm()
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "populateEditFormStart",
                    "console.log('=== POPULATING EDIT FORM STARTED ===');", true);
                Debug.WriteLine("ClientProfile: PopulateEditForm started");

                int userId = Login.GetCurrentUserID();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get data from both Users and ClientProfiles tables
                    string query = @"
                        SELECT 
                            u.FirstName as UserFirstName, u.LastName as UserLastName, u.Email as UserEmail,
                            cp.FirstName, cp.LastName, cp.CompanyName, cp.Address, 
                            cp.City, cp.State, cp.ZipCode, cp.Bio, cp.Email
                        FROM Users u
                        LEFT JOIN ClientProfiles cp ON u.UserID = cp.UserID
                        WHERE u.UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Use client profile data if available, otherwise use Users table data
                                string firstName = reader["FirstName"]?.ToString() ?? reader["UserFirstName"]?.ToString() ?? "";
                                string lastName = reader["LastName"]?.ToString() ?? reader["UserLastName"]?.ToString() ?? "";
                                string email = reader["Email"]?.ToString() ?? reader["UserEmail"]?.ToString() ?? "";

                                txtFirstName.Text = firstName;
                                txtLastName.Text = lastName;
                                txtEditEmail.Text = email;
                                txtEditPhone.Text = ""; // Phone not available in current schema
                                txtCompanyName.Text = reader["CompanyName"]?.ToString() ?? "";
                                txtAddress.Text = reader["Address"]?.ToString() ?? "";
                                txtCity.Text = reader["City"]?.ToString() ?? "";
                                txtState.Text = reader["State"]?.ToString() ?? "";
                                txtZipCode.Text = reader["ZipCode"]?.ToString() ?? "";
                                txtBio.Text = reader["Bio"]?.ToString() ?? "";

                                ScriptManager.RegisterStartupScript(this, GetType(), "editFormPopulated",
                                    "console.log('Edit form populated successfully');", true);
                                Debug.WriteLine("ClientProfile: Edit form populated successfully");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string populateError = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "populateEditFormError",
                    $"console.error('Error populating edit form: {populateError}');", true);
                Debug.WriteLine($"ClientProfile: Error populating edit form: {ex.Message}");
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "saveProfileStart",
                    "console.log('=== SAVE PROFILE STARTED ===');", true);
                Debug.WriteLine("ClientProfile: btnSaveProfile_Click started");

                if (!Login.IsUserLoggedIn())
                {
                    ShowAlert("Session expired. Please login again.", "error");
                    return;
                }

                int userId = Login.GetCurrentUserID();
                if (userId <= 0)
                {
                    ShowAlert("Invalid user session. Please login again.", "error");
                    return;
                }

                // Get form data (excluding phone since it's not in database)
                string firstName = txtFirstName.Text?.Trim() ?? "";
                string lastName = txtLastName.Text?.Trim() ?? "";
                string email = txtEditEmail.Text?.Trim() ?? "";
                string companyName = txtCompanyName.Text?.Trim() ?? "";
                string address = txtAddress.Text?.Trim() ?? "";
                string city = txtCity.Text?.Trim() ?? "";
                string state = txtState.Text?.Trim() ?? "";
                string zipCode = txtZipCode.Text?.Trim() ?? "";
                string bio = txtBio.Text?.Trim() ?? "";

                // Basic validation
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(email))
                {
                    ShowAlert("First name, last name, and email are required.", "error");
                    ScriptManager.RegisterStartupScript(this, GetType(), "keepModalOpen", "openEditModal();", true);
                    return;
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "formDataLog",
                    $"console.log('Form data - Name: {firstName} {lastName}, Email: {email}');", true);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    ScriptManager.RegisterStartupScript(this, GetType(), "dbConnectionSuccess",
                        "console.log('Database connection opened for save');", true);

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Update Users table
                            string updateUserQuery = @"
                        UPDATE Users 
                        SET FirstName = @FirstName, LastName = @LastName, Email = @Email
                        WHERE UserID = @UserID";

                            using (SqlCommand cmd = new SqlCommand(updateUserQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@FirstName", firstName);
                                cmd.Parameters.AddWithValue("@LastName", lastName);
                                cmd.Parameters.AddWithValue("@Email", email);
                                cmd.Parameters.AddWithValue("@UserID", userId);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                ScriptManager.RegisterStartupScript(this, GetType(), "userTableUpdated",
                                    $"console.log('Users table updated, rows affected: {rowsAffected}');", true);
                            }

                            // Step 2: Check if client profile exists
                            string checkClientQuery = "SELECT ClientID FROM ClientProfiles WHERE UserID = @UserID";
                            int clientId = 0;

                            using (SqlCommand cmd = new SqlCommand(checkClientQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserID", userId);
                                object result = cmd.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    clientId = Convert.ToInt32(result);
                                }
                            }

                            // Step 3: Update or Insert ClientProfiles (WITHOUT Phone field)
                            if (clientId > 0)
                            {
                                // Update existing client profile
                                string updateClientQuery = @"
                            UPDATE ClientProfiles 
                            SET FirstName = @FirstName, LastName = @LastName, Email = @Email, 
                                CompanyName = @CompanyName, Address = @Address, 
                                City = @City, State = @State, ZipCode = @ZipCode, Bio = @Bio
                            WHERE UserID = @UserID";

                                using (SqlCommand cmd = new SqlCommand(updateClientQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                                    cmd.Parameters.AddWithValue("@LastName", lastName);
                                    cmd.Parameters.AddWithValue("@Email", email);
                                    cmd.Parameters.AddWithValue("@CompanyName", string.IsNullOrEmpty(companyName) ? (object)DBNull.Value : companyName);
                                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);
                                    cmd.Parameters.AddWithValue("@City", string.IsNullOrEmpty(city) ? (object)DBNull.Value : city);
                                    cmd.Parameters.AddWithValue("@State", string.IsNullOrEmpty(state) ? (object)DBNull.Value : state);
                                    cmd.Parameters.AddWithValue("@ZipCode", string.IsNullOrEmpty(zipCode) ? (object)DBNull.Value : zipCode);
                                    cmd.Parameters.AddWithValue("@Bio", string.IsNullOrEmpty(bio) ? (object)DBNull.Value : bio);
                                    cmd.Parameters.AddWithValue("@UserID", userId);

                                    int rowsAffected = cmd.ExecuteNonQuery();
                                    ScriptManager.RegisterStartupScript(this, GetType(), "clientProfileUpdated",
                                        $"console.log('Client profile updated, rows affected: {rowsAffected}');", true);
                                }
                            }
                            else
                            {
                                // Insert new client profile
                                string insertClientQuery = @"
                            INSERT INTO ClientProfiles (UserID, FirstName, LastName, Email, 
                                                       CompanyName, Address, City, State, ZipCode, Bio)
                            VALUES (@UserID, @FirstName, @LastName, @Email, 
                                   @CompanyName, @Address, @City, @State, @ZipCode, @Bio)";

                                using (SqlCommand cmd = new SqlCommand(insertClientQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", userId);
                                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                                    cmd.Parameters.AddWithValue("@LastName", lastName);
                                    cmd.Parameters.AddWithValue("@Email", email);
                                    cmd.Parameters.AddWithValue("@CompanyName", string.IsNullOrEmpty(companyName) ? (object)DBNull.Value : companyName);
                                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);
                                    cmd.Parameters.AddWithValue("@City", string.IsNullOrEmpty(city) ? (object)DBNull.Value : city);
                                    cmd.Parameters.AddWithValue("@State", string.IsNullOrEmpty(state) ? (object)DBNull.Value : state);
                                    cmd.Parameters.AddWithValue("@ZipCode", string.IsNullOrEmpty(zipCode) ? (object)DBNull.Value : zipCode);
                                    cmd.Parameters.AddWithValue("@Bio", string.IsNullOrEmpty(bio) ? (object)DBNull.Value : bio);

                                    int rowsAffected = cmd.ExecuteNonQuery();
                                    ScriptManager.RegisterStartupScript(this, GetType(), "clientProfileInserted",
                                        $"console.log('New client profile created, rows affected: {rowsAffected}');", true);
                                }
                            }

                            // Step 4: Commit transaction
                            transaction.Commit();

                            ScriptManager.RegisterStartupScript(this, GetType(), "profileSaveSuccess",
                                "console.log('Profile saved successfully, reloading data');", true);
                            Debug.WriteLine("ClientProfile: Profile saved successfully");

                            // Step 5: Reload data to reflect changes
                            LoadUserData();
                            LoadClientStatistics();
                            PopulateEditForm();

                            // Step 6: Show success message and close modal
                            ShowAlert("Profile updated successfully!", "success");
                            ScriptManager.RegisterStartupScript(this, GetType(), "closeModalScript",
                                "setTimeout(function() { closeEditModal(); }, 1500);", true);
                        }
                        catch (Exception transactionEx)
                        {
                            transaction.Rollback();
                            ScriptManager.RegisterStartupScript(this, GetType(), "transactionError",
                                $"console.error('Transaction error: {transactionEx.Message.Replace("'", "\\'")}');", true);
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string saveError = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "profileSaveError",
                    $"console.error('Error saving profile: {saveError}');", true);
                Debug.WriteLine($"ClientProfile: Error saving profile: {ex.Message}");
                Debug.WriteLine($"ClientProfile: Stack trace: {ex.StackTrace}");

                ShowAlert("An error occurred while saving your profile. Please try again.", "error");

                // Keep modal open and remove loading state
                ScriptManager.RegisterStartupScript(this, GetType(), "modalErrorScript", @"
            setTimeout(function() {
                openEditModal();
                const saveBtn = document.getElementById('" + btnSaveProfile.ClientID + @"');
                if (saveBtn) {
                    saveBtn.classList.remove('loading');
                    saveBtn.disabled = false;
                }
            }, 100);
        ", true);
            }
        }

        private void LoadClientStatistics()
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "loadStatsStart",
                    "console.log('=== LOADING CLIENT STATISTICS STARTED ===');", true);
                Debug.WriteLine("ClientProfile: LoadClientStatistics started");

                int userId = Login.GetCurrentUserID();
                int clientId = GetCurrentClientID();

                ScriptManager.RegisterStartupScript(this, GetType(), "clientIdLog",
                    $"console.log('Using UserID: {userId}, ClientID: {clientId} for statistics');", true);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    ScriptManager.RegisterStartupScript(this, GetType(), "statsConnectionSuccess",
                        "console.log('Statistics database connection opened');", true);

                    // Get total bookings
                    string totalBookingsQuery = "SELECT COUNT(*) FROM Bookings WHERE ClientID = @ClientID";
                    using (SqlCommand cmd = new SqlCommand(totalBookingsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        object result = cmd.ExecuteScalar();
                        int totalBookings = result != null ? Convert.ToInt32(result) : 0;
                        lblTotalBookings.Text = totalBookings.ToString();

                        ScriptManager.RegisterStartupScript(this, GetType(), "totalBookingsLog",
                            $"console.log('Total bookings: {totalBookings}');", true);
                    }

                    // Get active bookings (Pending, Confirmed)
                    string activeBookingsQuery = @"
                        SELECT COUNT(*) FROM Bookings 
                        WHERE ClientID = @ClientID 
                        AND Status IN ('Pending', 'Confirmed')";
                    using (SqlCommand cmd = new SqlCommand(activeBookingsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        object result = cmd.ExecuteScalar();
                        int activeBookings = result != null ? Convert.ToInt32(result) : 0;
                        lblActiveBookings.Text = activeBookings.ToString();

                        ScriptManager.RegisterStartupScript(this, GetType(), "activeBookingsLog",
                            $"console.log('Active bookings: {activeBookings}');", true);
                    }

                    // Get completed bookings
                    string completedBookingsQuery = @"
                        SELECT COUNT(*) FROM Bookings 
                        WHERE ClientID = @ClientID 
                        AND Status = 'Completed'";
                    using (SqlCommand cmd = new SqlCommand(completedBookingsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        object result = cmd.ExecuteScalar();
                        int completedBookings = result != null ? Convert.ToInt32(result) : 0;
                        lblCompletedBookings.Text = completedBookings.ToString();

                        ScriptManager.RegisterStartupScript(this, GetType(), "completedBookingsLog",
                            $"console.log('Completed bookings: {completedBookings}');", true);
                    }

                    // Get total amount spent (from completed bookings with final price)
                    string totalSpentQuery = @"
                        SELECT ISNULL(SUM(FinalPrice), 0) FROM Bookings 
                        WHERE ClientID = @ClientID 
                        AND Status = 'Completed' 
                        AND FinalPrice IS NOT NULL";
                    using (SqlCommand cmd = new SqlCommand(totalSpentQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        object result = cmd.ExecuteScalar();
                        decimal totalSpent = result != null ? Convert.ToDecimal(result) : 0;
                        lblFavoritePhotographers.Text = "$" + totalSpent.ToString("F2");

                        ScriptManager.RegisterStartupScript(this, GetType(), "totalSpentLog",
                            $"console.log('Total spent: ${totalSpent.ToString("F2")}');", true);
                    }

                    ScriptManager.RegisterStartupScript(this, GetType(), "statisticsSuccess",
                        "console.log('Real statistics loaded successfully');", true);
                    Debug.WriteLine("ClientProfile: Real statistics loaded successfully");
                }
            }
            catch (Exception ex)
            {
                string statsError = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "statisticsError",
                    $"console.error('Error loading statistics: {statsError}');", true);
                Debug.WriteLine($"ClientProfile: Error loading statistics: {ex.Message}");

                // Set default values on error
                lblTotalBookings.Text = "0";
                lblActiveBookings.Text = "0";
                lblCompletedBookings.Text = "0";
                lblFavoritePhotographers.Text = "$0.00";
            }
        }

        private int GetCurrentClientID()
        {
            try
            {
                int userId = Login.GetCurrentUserID();

                ScriptManager.RegisterStartupScript(this, GetType(), "getClientIdStart",
                    $"console.log('Getting ClientID for UserID: {userId}');", true);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ClientID FROM ClientProfiles WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int clientID = Convert.ToInt32(result);
                            ScriptManager.RegisterStartupScript(this, GetType(), "clientIdFound",
                                $"console.log('Found ClientID: {clientID} for UserID: {userId}');", true);
                            Debug.WriteLine($"Found ClientID: {clientID} for UserID: {userId}");
                            return clientID;
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "noClientIdFallback",
                                $"console.warn('No ClientID found for UserID: {userId}, using UserID as fallback');", true);
                            Debug.WriteLine($"No ClientID found for UserID: {userId}, using UserID as fallback");
                            return userId;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string clientIdError = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "clientIdError",
                    $"console.error('Error getting client ID: {clientIdError}');", true);
                Debug.WriteLine($"Error getting client ID: {ex.Message}");
                return Login.GetCurrentUserID(); // Fallback to UserID
            }
        }

        protected void btnEditProfile_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "editProfileClick",
                    "console.log('Edit profile button clicked');", true);
                Debug.WriteLine("ClientProfile: Edit profile button clicked");
                Response.Redirect("~/Client/EditProfile.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                string editError = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, GetType(), "editProfileError",
                    $"console.error('Error in btnEditProfile_Click: {editError}');", true);
                Debug.WriteLine($"ClientProfile: Error in btnEditProfile_Click: {ex.Message}");
                ShowAlert("An error occurred while navigating to edit profile.", "error");
            }
        }

        private void ShowAlert(string message, string type = "info")
        {
            try
            {
                lblAlert.Text = message;
                pnlAlert.Visible = true;

                switch (type)
                {
                    case "error":
                        pnlAlert.CssClass = "alert alert-danger";
                        ScriptManager.RegisterStartupScript(this, GetType(), "alertError",
                            $"console.error('Alert shown - Error: {message.Replace("'", "\\'")}');", true);
                        break;
                    case "success":
                        pnlAlert.CssClass = "alert alert-success";
                        ScriptManager.RegisterStartupScript(this, GetType(), "alertSuccess",
                            $"console.log('Alert shown - Success: {message.Replace("'", "\\'")}');", true);
                        break;
                    default:
                        pnlAlert.CssClass = "alert alert-info";
                        ScriptManager.RegisterStartupScript(this, GetType(), "alertInfo",
                            $"console.info('Alert shown - Info: {message.Replace("'", "\\'")}');", true);
                        break;
                }

                Debug.WriteLine($"ClientProfile: Alert shown - {type}: {message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientProfile: Error showing alert: {ex.Message}");
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "pagePreRender",
                "console.log('=== CLIENT PROFILE PAGE PRERENDER COMPLETED ===');", true);
            Debug.WriteLine("ClientProfile: Page_PreRender completed");
        }
    }
}