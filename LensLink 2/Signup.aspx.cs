using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace LensLink_2
{
    public partial class Signup : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMessage.Text = "";
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";

                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text.Trim();
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string role = ddlRole.SelectedValue;

                // General field validation
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(role))
                {
                    ShowError("Please fill in all required fields.");
                    return;
                }

                // Backend email format check
                if (!IsValidEmail(email))
                {
                    ShowError("Please enter a valid email address.");
                    return;
                }

                if (password.Length < 6)
                {
                    ShowError("Password must be at least 6 characters long.");
                    return;
                }

                // Role-specific validation (but we'll store the extra data in the Users table or ignore it)
                if (role == "Client")
                {
                    if (string.IsNullOrWhiteSpace(txtCompanyName.Text) ||
                        string.IsNullOrWhiteSpace(txtClientAddress.Text) ||
                        string.IsNullOrWhiteSpace(txtClientCity.Text) ||
                        string.IsNullOrWhiteSpace(txtClientState.Text) ||
                        string.IsNullOrWhiteSpace(txtClientZip.Text))
                    {
                        ShowError("Please fill in all Client details.");
                        return;
                    }
                }
                else if (role == "Photographer")
                {
                    if (string.IsNullOrWhiteSpace(txtBusinessName.Text) ||
                        string.IsNullOrWhiteSpace(txtBio.Text))
                    {
                        ShowError("Please fill in Business Name and Bio.");
                        return;
                    }
                }

                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"]?.ConnectionString;

                if (string.IsNullOrEmpty(connectionString))
                {
                    ShowError("Database connection not configured. Please contact administrator.");
                    return;
                }

                string hashedPassword = ComputeSha256Hash(password);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if email already exists
                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", email);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            ShowError("This email is already registered. Please use another.");
                            return;
                        }
                    }

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Insert into Users
                            string insertUserQuery = @"
                                INSERT INTO Users (Email, PasswordHash, FirstName, LastName, PhoneNumber, UserType, IsActive, IsEmailVerified, CreatedAt, UpdatedAt)
                                VALUES (@Email, @PasswordHash, @FirstName, @LastName, @PhoneNumber, @UserType, 1, 0, GETDATE(), GETDATE());
                                SELECT CAST(SCOPE_IDENTITY() AS int);";

                            int userId;
                            using (SqlCommand cmd = new SqlCommand(insertUserQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Email", email);
                                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                                cmd.Parameters.AddWithValue("@FirstName", firstName);
                                cmd.Parameters.AddWithValue("@LastName", lastName);
                                cmd.Parameters.AddWithValue("@PhoneNumber", phone);
                                cmd.Parameters.AddWithValue("@UserType", role);

                                object result = cmd.ExecuteScalar();
                                if (result == null || result == DBNull.Value)
                                {
                                    throw new Exception("Failed to create user account.");
                                }
                                userId = Convert.ToInt32(result);
                            }

                            // Insert role-specific data
                            if (role == "Client")
                            {
                                string insertClientQuery = @"
                                    INSERT INTO ClientProfiles (UserID, FirstName, LastName, Email, CompanyName, Address, City, State, ZipCode)
                                    VALUES (@UserID, @FirstName, @LastName, @Email, @CompanyName, @Address, @City, @State, @ZipCode);";

                                using (SqlCommand cmd = new SqlCommand(insertClientQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", userId);
                                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                                    cmd.Parameters.AddWithValue("@LastName", lastName);
                                    cmd.Parameters.AddWithValue("@Email", email);
                                    cmd.Parameters.AddWithValue("@CompanyName", txtCompanyName.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Address", txtClientAddress.Text.Trim());
                                    cmd.Parameters.AddWithValue("@City", txtClientCity.Text.Trim());
                                    cmd.Parameters.AddWithValue("@State", txtClientState.Text.Trim());
                                    cmd.Parameters.AddWithValue("@ZipCode", txtClientZip.Text.Trim());

                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else if (role == "Photographer")
                            {
                                // Only insert columns that exist in your PhotographerProfiles table
                                string insertPhotographerQuery = @"
                                    INSERT INTO PhotographerProfiles (UserID, FirstName, LastName, BusinessName, Bio, IsVerified)
                                    VALUES (@UserID, @FirstName, @LastName, @BusinessName, @Bio, 0);";

                                using (SqlCommand cmd = new SqlCommand(insertPhotographerQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", userId);
                                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                                    cmd.Parameters.AddWithValue("@LastName", lastName);
                                    cmd.Parameters.AddWithValue("@BusinessName", txtBusinessName.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Bio", txtBio.Text.Trim());

                                    cmd.ExecuteNonQuery();
                                }

                                // Note: Experience, Address, City, State, ZipCode, Email are not stored 
                                // in PhotographerProfiles table. You can either:
                                // 1. Add these columns to the table later, OR
                                // 2. Create a separate table for additional photographer info, OR  
                                // 3. Store this info in a JSON field if your SQL Server supports it
                            }

                            transaction.Commit();

                            ShowSuccess("Registration successful! Welcome to LensLink!");
                            ClearForm();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            ShowError("Registration failed: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("An error occurred: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text = message;

            string script = @"
                setTimeout(function() {
                    var errorDiv = document.querySelector('.error-message');
                    if (errorDiv) {
                        errorDiv.classList.add('show');
                        setTimeout(function() {
                            errorDiv.classList.remove('show');
                        }, 8000);
                    }
                }, 100);";

            ClientScript.RegisterStartupScript(this.GetType(), "ShowError", script, true);
        }

        private void ShowSuccess(string message)
        {
            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = message;

            string script = @"
                setTimeout(function() {
                    var errorDiv = document.querySelector('.error-message');
                    if (errorDiv) {
                        errorDiv.style.background = 'rgba(34, 197, 94, 0.1)';
                        errorDiv.style.borderColor = 'rgba(34, 197, 94, 0.2)';
                        errorDiv.style.color = '#16a34a';
                        errorDiv.classList.add('show');
                        setTimeout(function() {
                            errorDiv.classList.remove('show');
                        }, 5000);
                    }
                }, 100);";

            ClientScript.RegisterStartupScript(this.GetType(), "ShowSuccess", script, true);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void ClearForm()
        {
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPhone.Text = "";
            ddlRole.SelectedIndex = 0;
            txtCompanyName.Text = "";
            txtClientAddress.Text = "";
            txtClientCity.Text = "";
            txtClientState.Text = "";
            txtClientZip.Text = "";
            txtBusinessName.Text = "";
            txtBio.Text = "";
            txtExperience.Text = "";
            txtPhotographerAddress.Text = "";
            txtPhotographerCity.Text = "";
            txtPhotographerState.Text = "";
            txtPhotographerZip.Text = "";
        }
    }
}