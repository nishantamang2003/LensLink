using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Diagnostics;

namespace LensLink_2
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("=== LOGIN PAGE LOAD ===");
                Console.WriteLine("=== LOGIN PAGE LOAD ===");
                Debug.WriteLine($"IsPostBack: {IsPostBack}");
                Console.WriteLine($"IsPostBack: {IsPostBack}");
                Debug.WriteLine($"Request URL: {Request.Url}");
                Console.WriteLine($"Request URL: {Request.Url}");
                Debug.WriteLine($"User Agent: {Request.UserAgent}");
                Console.WriteLine($"User Agent: {Request.UserAgent}");

                if (!IsPostBack)
                {
                    Debug.WriteLine("First page load - clearing any existing messages");
                    Console.WriteLine("First page load - clearing any existing messages");
                    lblLoginMessage.Text = "";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in Page_Load: {ex.Message}");
                Console.WriteLine($"Error in Page_Load: {ex.Message}");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("=== LOGIN ATTEMPT STARTED ===");
            Console.WriteLine("=== LOGIN ATTEMPT STARTED ===");

            try
            {
                string email = txtLoginEmail.Text.Trim();
                string password = txtLoginPassword.Text.Trim();

                Debug.WriteLine($"Login attempt for email: {email}");
                Console.WriteLine($"Login attempt for email: {email}");
                Debug.WriteLine($"Password length: {password.Length}");
                Console.WriteLine($"Password length: {password.Length}");

                // ✅ Hardcoded Admin Credentials
                string adminEmail = "admin@lenslink.com";
                string adminPassword = "admin123";
                string adminPasswordHash = ComputeSha256Hash(adminPassword);

                if (email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase) &&
                    ComputeSha256Hash(password) == adminPasswordHash)
                {
                    Debug.WriteLine("Hardcoded admin login successful");
                    Console.WriteLine("Hardcoded admin login successful");

                    // Create session for admin
                    CreateUserSession(-1, adminEmail, "Admin", "", "admin");

                    lblLoginMessage.Text = "Admin login successful! Redirecting...";
                    lblLoginMessage.ForeColor = System.Drawing.Color.Green;

                    Response.Redirect("~/Admin/Dashboard.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    string errorMsg = "Please enter both email and password.";
                    lblLoginMessage.Text = errorMsg;
                    lblLoginMessage.ForeColor = System.Drawing.Color.Red;
                    Debug.WriteLine($"Login failed: {errorMsg}");
                    Console.WriteLine($"Login failed: {errorMsg}");
                    return;
                }

                string hashedPassword = ComputeSha256Hash(password);
                Debug.WriteLine($"Password hashed: {hashedPassword}");
                Console.WriteLine($"Password hashed: {hashedPassword}");

                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;
                Debug.WriteLine($"Connection string configured: {!string.IsNullOrEmpty(connectionString)}");
                Console.WriteLine($"Connection string configured: {!string.IsNullOrEmpty(connectionString)}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    Debug.WriteLine("Attempting to open database connection...");
                    Console.WriteLine("Attempting to open database connection...");
                    conn.Open();
                    Debug.WriteLine("Database connection opened successfully");
                    Console.WriteLine("Database connection opened successfully");

                    string loginQuery = @"
                        SELECT UserID, Email, FirstName, LastName, UserType, IsActive, IsEmailVerified, PasswordHash
                        FROM Users 
                        WHERE Email = @Email AND PasswordHash = @PasswordHash";

                    using (SqlCommand cmd = new SqlCommand(loginQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                        Debug.WriteLine("Executing login query...");
                        Console.WriteLine("Executing login query...");
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Debug.WriteLine("User found in database - processing login");
                                Console.WriteLine("User found in database - processing login");

                                bool isActive = Convert.ToBoolean(reader["IsActive"]);
                                Debug.WriteLine($"Account active status: {isActive}");
                                Console.WriteLine($"Account active status: {isActive}");

                                if (!isActive)
                                {
                                    string errorMsg = "Your account has been deactivated. Please contact support.";
                                    lblLoginMessage.Text = errorMsg;
                                    lblLoginMessage.ForeColor = System.Drawing.Color.Red;
                                    Debug.WriteLine($"Login failed: {errorMsg}");
                                    Console.WriteLine($"Login failed: {errorMsg}");
                                    return;
                                }

                                int userId = Convert.ToInt32(reader["UserID"]);
                                string firstName = reader["FirstName"].ToString();
                                string lastName = reader["LastName"].ToString();
                                string userType = reader["UserType"].ToString();
                                bool isEmailVerified = Convert.ToBoolean(reader["IsEmailVerified"]);

                                Debug.WriteLine($"User details - ID: {userId}, Name: {firstName} {lastName}, Type: {userType}, EmailVerified: {isEmailVerified}");
                                Console.WriteLine($"User details - ID: {userId}, Name: {firstName} {lastName}, Type: {userType}, EmailVerified: {isEmailVerified}");

                                reader.Close();
                                Debug.WriteLine("Reader closed");
                                Console.WriteLine("Reader closed");

                                UpdateLastLogin(conn, userId);

                                CreateUserSession(userId, email, firstName, lastName, userType);
                                Debug.WriteLine("User session created successfully");
                                Console.WriteLine("User session created successfully");

                                lblLoginMessage.Text = "Login successful! Redirecting...";
                                lblLoginMessage.ForeColor = System.Drawing.Color.Green;

                                RedirectUserBasedOnType(userType);
                            }
                            else
                            {
                                string errorMsg = "Invalid email or password.";
                                lblLoginMessage.Text = errorMsg;
                                lblLoginMessage.ForeColor = System.Drawing.Color.Red;
                                Debug.WriteLine($"Login failed: {errorMsg}");
                                Console.WriteLine($"Login failed: {errorMsg}");

                                reader.Close();
                                CheckUserExists(conn, email);
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                string errorMsg = "Database error occurred. Please try again.";
                lblLoginMessage.Text = errorMsg;
                lblLoginMessage.ForeColor = System.Drawing.Color.Red;
                Debug.WriteLine($"SQL Error during login: {sqlEx.Message}");
                Console.WriteLine($"SQL Error during login: {sqlEx.Message}");
                Debug.WriteLine($"SQL Error Number: {sqlEx.Number}");
                Console.WriteLine($"SQL Error Number: {sqlEx.Number}");
                Debug.WriteLine($"SQL Error Severity: {sqlEx.Class}");
                Console.WriteLine($"SQL Error Severity: {sqlEx.Class}");
                Debug.WriteLine($"SQL Error State: {sqlEx.State}");
                Console.WriteLine($"SQL Error State: {sqlEx.State}");
                Debug.WriteLine($"Stack trace: {sqlEx.StackTrace}");
                Console.WriteLine($"Stack trace: {sqlEx.StackTrace}");
            }
            catch (Exception ex)
            {
                string errorMsg = "An error occurred during login. Please try again.";
                lblLoginMessage.Text = errorMsg;
                lblLoginMessage.ForeColor = System.Drawing.Color.Red;
                Debug.WriteLine($"General error during login: {ex.Message}");
                Console.WriteLine($"General error during login: {ex.Message}");
                Debug.WriteLine($"Error type: {ex.GetType().Name}");
                Console.WriteLine($"Error type: {ex.GetType().Name}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }

            Debug.WriteLine("=== LOGIN ATTEMPT COMPLETED ===");
            Console.WriteLine("=== LOGIN ATTEMPT COMPLETED ===");
        }

        private void CheckUserExists(SqlConnection conn, string email)
        {
            try
            {
                Debug.WriteLine($"Checking if user exists with email: {email}");
                Console.WriteLine($"Checking if user exists with email: {email}");

                string checkQuery = "SELECT UserID, Email, FirstName, LastName, UserType FROM Users WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Debug.WriteLine($"User exists - ID: {reader["UserID"]}, Name: {reader["FirstName"]} {reader["LastName"]}, Type: {reader["UserType"]}");
                            Console.WriteLine($"User exists - ID: {reader["UserID"]}, Name: {reader["FirstName"]} {reader["LastName"]}, Type: {reader["UserType"]}");
                            Debug.WriteLine("Password hash mismatch - user exists but password is incorrect");
                            Console.WriteLine("Password hash mismatch - user exists but password is incorrect");
                        }
                        else
                        {
                            Debug.WriteLine("No user found with this email address");
                            Console.WriteLine("No user found with this email address");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking user existence: {ex.Message}");
                Console.WriteLine($"Error checking user existence: {ex.Message}");
            }
        }

        private void UpdateLastLogin(SqlConnection conn, int userId)
        {
            try
            {
                Debug.WriteLine($"Updating last login time for user ID: {userId}");
                Console.WriteLine($"Updating last login time for user ID: {userId}");

                string updateQuery = "UPDATE Users SET LastLoginAt = GETDATE() WHERE UserID = @UserID";
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    Debug.WriteLine($"Last login time updated - Rows affected: {rowsAffected}");
                    Console.WriteLine($"Last login time updated - Rows affected: {rowsAffected}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error updating last login: {ex.Message}");
                Console.WriteLine($"Error updating last login: {ex.Message}");
            }
        }

        private void CreateUserSession(int userId, string email, string firstName, string lastName, string userType)
        {
            try
            {
                Debug.WriteLine($"Creating session for user: {firstName} {lastName} (ID: {userId}, Type: {userType})");
                Console.WriteLine($"Creating session for user: {firstName} {lastName} (ID: {userId}, Type: {userType})");

                Session.Clear();
                Debug.WriteLine("Existing session cleared");
                Console.WriteLine("Existing session cleared");

                Session["UserID"] = userId;
                Session["UserEmail"] = email;
                Session["UserFirstName"] = firstName;
                Session["UserLastName"] = lastName;
                Session["UserType"] = userType;
                Session["UserFullName"] = $"{firstName} {lastName}".Trim();
                Session["LoginTime"] = DateTime.Now;
                Session.Timeout = 30;

                Debug.WriteLine("Session variables created:");
                Console.WriteLine("Session variables created:");
                Debug.WriteLine($"  - UserID: {Session["UserID"]}");
                Console.WriteLine($"  - UserID: {Session["UserID"]}");
                Debug.WriteLine($"  - UserEmail: {Session["UserEmail"]}");
                Console.WriteLine($"  - UserEmail: {Session["UserEmail"]}");
                Debug.WriteLine($"  - UserFirstName: {Session["UserFirstName"]}");
                Console.WriteLine($"  - UserFirstName: {Session["UserFirstName"]}");
                Debug.WriteLine($"  - UserLastName: {Session["UserLastName"]}");
                Console.WriteLine($"  - UserLastName: {Session["UserLastName"]}");
                Debug.WriteLine($"  - UserType: {Session["UserType"]}");
                Console.WriteLine($"  - UserType: {Session["UserType"]}");
                Debug.WriteLine($"  - UserFullName: {Session["UserFullName"]}");
                Console.WriteLine($"  - UserFullName: {Session["UserFullName"]}");
                Debug.WriteLine($"  - LoginTime: {Session["LoginTime"]}");
                Console.WriteLine($"  - LoginTime: {Session["LoginTime"]}");
                Debug.WriteLine($"  - Session Timeout: {Session.Timeout} minutes");
                Console.WriteLine($"  - Session Timeout: {Session.Timeout} minutes");

                // Special handling for Photographer type - get PhotographerID
                if (userType.ToLower() == "photographer")
                {
                    GetPhotographerID(userId);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error creating session: {ex.Message}");
                Console.WriteLine($"Error creating session: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        private void GetPhotographerID(int userId)
        {
            try
            {
                Debug.WriteLine($"Getting PhotographerID for UserID: {userId}");
                Console.WriteLine($"Getting PhotographerID for UserID: {userId}");

                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            int photographerID = Convert.ToInt32(result);
                            Session["PhotographerID"] = photographerID;
                            Debug.WriteLine($"PhotographerID set in session: {photographerID}");
                            Console.WriteLine($"PhotographerID set in session: {photographerID}");
                        }
                        else
                        {
                            Debug.WriteLine("No PhotographerProfile found for this user");
                            Console.WriteLine("No PhotographerProfile found for this user");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting PhotographerID: {ex.Message}");
                Console.WriteLine($"Error getting PhotographerID: {ex.Message}");
            }
        }

        private void RedirectUserBasedOnType(string userType)
        {
            try
            {
                Debug.WriteLine($"Redirecting user based on type: {userType}");
                Console.WriteLine($"Redirecting user based on type: {userType}");

                string redirectUrl = "";

                switch (userType.ToLower())
                {
                    case "client":
                        redirectUrl = "~/Client/ClientProfile.aspx";
                        break;
                    case "photographer":
                        redirectUrl = "~/Photographer/Dashboard.aspx";
                        break;
                    case "admin":
                        redirectUrl = "~/Admin/AdminDashboard.aspx";
                        break;
                    default:
                        throw new Exception($"Unknown user type: {userType}");
                }

                ClearLoginForm();

                string physicalPath = Server.MapPath(redirectUrl);
                Debug.WriteLine($"Physical path: {physicalPath}");
                Console.WriteLine($"Physical path: {physicalPath}");
                Debug.WriteLine($"File exists: {System.IO.File.Exists(physicalPath)}");
                Console.WriteLine($"File exists: {System.IO.File.Exists(physicalPath)}");

                Response.Redirect(redirectUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error during redirect: {ex.Message}");
                Console.WriteLine($"Error during redirect: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                lblLoginMessage.Text = "Login successful but redirection failed. Please navigate manually.";
                lblLoginMessage.ForeColor = System.Drawing.Color.Orange;
            }
        }

        private void ClearLoginForm()
        {
            try
            {
                txtLoginEmail.Text = "";
                txtLoginPassword.Text = "";
                lblLoginMessage.Text = "";
                Debug.WriteLine("Login form cleared successfully");
                Console.WriteLine("Login form cleared successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error clearing login form: {ex.Message}");
                Console.WriteLine($"Error clearing login form: {ex.Message}");
            }
        }

        public static string ComputeSha256Hash(string rawData)
        {
            try
            {
                using (SHA256 sha256Hash = SHA256.Create())
                {
                    byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                    StringBuilder builder = new StringBuilder();
                    foreach (byte b in bytes)
                    {
                        builder.Append(b.ToString("x2"));
                    }
                    string hash = builder.ToString();
                    Debug.WriteLine($"Hash computed successfully, length: {hash.Length}");
                    Console.WriteLine($"Hash computed successfully, length: {hash.Length}");
                    return hash;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error computing hash: {ex.Message}");
                Console.WriteLine($"Error computing hash: {ex.Message}");
                throw;
            }
        }

        public static bool IsUserLoggedIn()
        {
            try
            {
                bool isLoggedIn = HttpContext.Current.Session["UserID"] != null;
                Debug.WriteLine($"IsUserLoggedIn check: {isLoggedIn}");
                Console.WriteLine($"IsUserLoggedIn check: {isLoggedIn}");

                if (isLoggedIn)
                {
                    Debug.WriteLine($"Current user ID: {HttpContext.Current.Session["UserID"]}");
                    Console.WriteLine($"Current user ID: {HttpContext.Current.Session["UserID"]}");
                    Debug.WriteLine($"Current user type: {HttpContext.Current.Session["UserType"]}");
                    Console.WriteLine($"Current user type: {HttpContext.Current.Session["UserType"]}");
                }

                return isLoggedIn;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in IsUserLoggedIn: {ex.Message}");
                Console.WriteLine($"Error in IsUserLoggedIn: {ex.Message}");
                return false;
            }
        }

        public static int GetCurrentUserID()
        {
            try
            {
                if (IsUserLoggedIn())
                {
                    int userId = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
                    Debug.WriteLine($"GetCurrentUserID returning: {userId}");
                    Console.WriteLine($"GetCurrentUserID returning: {userId}");
                    return userId;
                }
                return 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetCurrentUserID: {ex.Message}");
                Console.WriteLine($"Error in GetCurrentUserID: {ex.Message}");
                return 0;
            }
        }

        public static string GetCurrentUserType()
        {
            try
            {
                if (IsUserLoggedIn())
                {
                    string userType = HttpContext.Current.Session["UserType"].ToString();
                    Debug.WriteLine($"GetCurrentUserType returning: {userType}");
                    Console.WriteLine($"GetCurrentUserType returning: {userType}");
                    return userType;
                }
                return "";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetCurrentUserType: {ex.Message}");
                Console.WriteLine($"Error in GetCurrentUserType: {ex.Message}");
                return "";
            }
        }

        public static void LogoutUser()
        {
            try
            {
                Debug.WriteLine("LogoutUser called");
                Console.WriteLine("LogoutUser called");
                HttpContext.Current.Session.Clear();
                HttpContext.Current.Session.Abandon();
                HttpContext.Current.Response.Redirect("~/Login.aspx");
                Debug.WriteLine("Redirected to login page");
                Console.WriteLine("Redirected to login page");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in LogoutUser: {ex.Message}");
                Console.WriteLine($"Error in LogoutUser: {ex.Message}");
            }
        }
    }
}