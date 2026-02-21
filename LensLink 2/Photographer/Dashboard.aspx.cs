using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LensLink_2.Photographer
{
    public partial class Dashboard1 : System.Web.UI.Page
    {
        private int photographerId;
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Disable unobtrusive validation to avoid jQuery dependency
            Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (!IsPostBack)
            {
                if (Session["UserID"] == null)
                {
                    Response.Redirect("~/User/Index.aspx");
                    return;
                }

                photographerId = GetPhotographerId(Convert.ToInt32(Session["UserID"]));
                if (photographerId == 0)
                {
                    Response.Redirect("~/User/Index.aspx");
                    return;
                }

                LoadPhotographerProfile();
                LoadVerificationStatus();
                LoadDashboardStats();
                LoadRecentBookings();
            }
        }

        private int GetPhotographerId(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT PhotographerID FROM PhotographerProfiles WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private void LoadPhotographerProfile()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT FirstName, LastName, BusinessName, PortfolioURL
                               FROM PhotographerProfiles 
                               WHERE PhotographerID = @PhotographerID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string firstName = reader["FirstName"].ToString();
                        string lastName = reader["LastName"].ToString();
                        string businessName = reader["BusinessName"].ToString();
                        string portfolioURL = reader["PortfolioURL"].ToString();

                        litPhotographerName.Text = !string.IsNullOrEmpty(businessName)
                            ? businessName
                            : $"{firstName} {lastName}";

                        // Set the portfolio URL in the textbox if it exists
                        if (!string.IsNullOrEmpty(portfolioURL))
                        {
                            txtPortfolioURL.Text = portfolioURL;
                        }
                    }
                }
            }
        }

        private void LoadVerificationStatus()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT pp.IsVerified, vr.Status as RequestStatus, vr.AdminRemarks, vr.ReviewDate
                               FROM PhotographerProfiles pp
                               LEFT JOIN VerificationRequests vr ON pp.PhotographerID = vr.PhotographerID 
                                  AND vr.RequestID = (SELECT TOP 1 RequestID FROM VerificationRequests 
                                                    WHERE PhotographerID = pp.PhotographerID 
                                                    ORDER BY RequestDate DESC)
                               WHERE pp.PhotographerID = @PhotographerID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        bool isVerified = Convert.ToBoolean(reader["IsVerified"]);
                        string requestStatus = reader["RequestStatus"] != DBNull.Value
                            ? reader["RequestStatus"].ToString()
                            : string.Empty;
                        string adminRemarks = reader["AdminRemarks"] != DBNull.Value
                            ? reader["AdminRemarks"].ToString()
                            : string.Empty;
                        DateTime? reviewDate = reader["ReviewDate"] != DBNull.Value
                            ? Convert.ToDateTime(reader["ReviewDate"])
                            : (DateTime?)null;

                        if (isVerified)
                        {
                            divVerificationStatus.Attributes["class"] = "verification-section verified";
                            spanVerificationIcon.InnerHtml = "✅ ";
                            litVerificationMessage.Text = "Your account is verified and ready to receive bookings!";
                            lblVerificationStatus.Text = "Verified";
                            lblVerificationStatus.CssClass = "status-completed";

                            // Hide the button using JavaScript
                            ScriptManager.RegisterStartupScript(this, GetType(), "HideVerifyBtn",
                                "document.getElementById('btnRequestVerification').style.display = 'none';", true);
                        }
                        else if (!string.IsNullOrEmpty(requestStatus) && requestStatus == "Pending")
                        {
                            divVerificationStatus.Attributes["class"] = "verification-section pending";
                            spanVerificationIcon.InnerHtml = "⏳ ";
                            litVerificationMessage.Text = "Your verification request is under review.";
                            lblVerificationStatus.Text = "Pending Review";
                            lblVerificationStatus.CssClass = "status-pending";

                            // Hide the button using JavaScript
                            ScriptManager.RegisterStartupScript(this, GetType(), "HideVerifyBtn",
                                "document.getElementById('btnRequestVerification').style.display = 'none';", true);
                        }
                        else if (!string.IsNullOrEmpty(requestStatus) && requestStatus == "Rejected")
                        {
                            divVerificationStatus.Attributes["class"] = "verification-section rejected";
                            spanVerificationIcon.InnerHtml = "❌ ";

                            // Show rejection message with admin remarks
                            string rejectionMessage = "Your verification request has been rejected.";
                            if (!string.IsNullOrEmpty(adminRemarks))
                            {
                                rejectionMessage += $" Reason: {adminRemarks}";
                            }
                            if (reviewDate.HasValue)
                            {
                                rejectionMessage += $" (Reviewed on: {reviewDate.Value:MMM dd, yyyy})";
                            }

                            litVerificationMessage.Text = rejectionMessage;
                            lblVerificationStatus.Text = "Rejected";
                            lblVerificationStatus.CssClass = "status-cancelled";

                            // Hide the button - photographer cannot re-apply
                            ScriptManager.RegisterStartupScript(this, GetType(), "HideVerifyBtn",
                                "document.getElementById('btnRequestVerification').style.display = 'none';", true);
                        }
                        else
                        {
                            divVerificationStatus.Attributes["class"] = "verification-section not-verified";
                            spanVerificationIcon.InnerHtml = "🔒 ";
                            litVerificationMessage.Text = "Your account is not verified yet. Get verified to receive more bookings!";
                            lblVerificationStatus.Text = "Not Verified";
                            lblVerificationStatus.CssClass = "status-cancelled";

                            // Show the button using JavaScript
                            ScriptManager.RegisterStartupScript(this, GetType(), "ShowVerifyBtn",
                                "document.getElementById('btnRequestVerification').style.display = 'block';", true);
                        }
                    }
                }
            }
        }

        private void LoadDashboardStats()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Bookings
                string query = "SELECT COUNT(*) FROM Bookings WHERE PhotographerID = @PhotographerID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                litTotalBookings.Text = cmd.ExecuteScalar().ToString();

                // Total Earnings
                query = "SELECT ISNULL(SUM(FinalPrice), 0) FROM Bookings WHERE PhotographerID = @PhotographerID AND Status = 'Completed'";
                cmd.CommandText = query;
                decimal totalEarnings = Convert.ToDecimal(cmd.ExecuteScalar());
                litTotalEarnings.Text = totalEarnings.ToString("C");

                // This Month Bookings
                query = @"SELECT COUNT(*) FROM Bookings 
                 WHERE PhotographerID = @PhotographerID 
                 AND MONTH(BookingDate) = MONTH(GETDATE()) 
                 AND YEAR(BookingDate) = YEAR(GETDATE())";
                cmd.CommandText = query;
                litThisMonthBookings.Text = cmd.ExecuteScalar().ToString();

                // Average Rating - Dynamic from Reviews table
                query = @"SELECT ISNULL(AVG(CAST(Rating AS DECIMAL(3,2))), 0) 
                 FROM Reviews 
                 WHERE PhotographerID = @PhotographerID AND IsVisible = 1";
                cmd.CommandText = query;
                object ratingResult = cmd.ExecuteScalar();

                if (ratingResult != null && ratingResult != DBNull.Value)
                {
                    decimal avgRating = Convert.ToDecimal(ratingResult);
                    litAverageRating.Text = avgRating.ToString("F1"); // Shows one decimal place like 4.5
                }
                else
                {
                    litAverageRating.Text = "0.0"; // No reviews yet
                }
            }
        }

        private void LoadRecentBookings()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT TOP 5 b.EventType, b.EventDate, b.Status, b.FinalPrice,
                               ISNULL(u.FirstName + ' ' + u.LastName, 'Client') as ClientName
                               FROM Bookings b
                               LEFT JOIN Users u ON b.ClientID = u.UserID
                               WHERE b.PhotographerID = @PhotographerID
                               ORDER BY b.BookingDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);

                conn.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                if (dt.Rows.Count > 0)
                {
                    rptRecentBookings.DataSource = dt;
                    rptRecentBookings.DataBind();
                    pnlNoBookings.Visible = false;
                }
                else
                {
                    pnlNoBookings.Visible = true;
                }
            }
        }

        protected void btnSubmitVerification_Click(object sender, EventArgs e)
        {
            try
            {
                photographerId = GetPhotographerId(Convert.ToInt32(Session["UserID"]));

                // Check if photographer already has a pending or rejected request
                if (HasPendingOrRejectedVerificationRequest())
                {
                    ShowMessage("You already have a verification request or your previous request was rejected. Contact support for assistance.", "warning");
                    return;
                }

                string portfolioURL = txtPortfolioURL.Text.Trim();
                string documentPath = "";

                // Handle file upload
                if (fileDocumentUpload.HasFile)
                {
                    // Validate file size (5MB max)
                    if (fileDocumentUpload.PostedFile.ContentLength > 5 * 1024 * 1024)
                    {
                        ShowMessage("File size must be less than 5MB", "warning");
                        return;
                    }

                    // Validate file type
                    string fileExtension = Path.GetExtension(fileDocumentUpload.FileName).ToLower();
                    if (fileExtension != ".pdf" && fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png")
                    {
                        ShowMessage("Only PDF, JPG, and PNG files are allowed.", "warning");
                        return;
                    }

                    // Create uploads directory if it doesn't exist
                    string uploadsFolder = Server.MapPath("~/Uploads/VerificationDocuments/");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Generate unique filename to prevent overwriting
                    string fileName = $"verification_{photographerId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    // Save the file
                    fileDocumentUpload.SaveAs(filePath);

                    // Store relative path in database
                    documentPath = $"~/Uploads/VerificationDocuments/{fileName}";
                }
                else
                {
                    ShowMessage("Please upload a verification document.", "warning");
                    return;
                }

                // Update PhotographerProfiles with portfolio URL if provided
                if (!string.IsNullOrEmpty(portfolioURL))
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string updateQuery = @"UPDATE PhotographerProfiles 
                                             SET PortfolioURL = @PortfolioURL 
                                             WHERE PhotographerID = @PhotographerID";

                        SqlCommand cmd = new SqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@PortfolioURL", portfolioURL);
                        cmd.Parameters.AddWithValue("@PhotographerID", photographerId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Insert new verification request
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string insertQuery = @"INSERT INTO VerificationRequests 
                                         (PhotographerID, RequestDate, Status, PortfolioURL, DocumentPath) 
                                         VALUES (@PhotographerID, GETDATE(), 'Pending', @PortfolioURL, @DocumentPath)";

                    SqlCommand cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@PhotographerID", photographerId);
                    cmd.Parameters.AddWithValue("@PortfolioURL", string.IsNullOrEmpty(portfolioURL) ? DBNull.Value : (object)portfolioURL);
                    cmd.Parameters.AddWithValue("@DocumentPath", documentPath);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        ShowMessage("Verification request submitted successfully! We will review your request within 24-48 hours.", "success");

                        // Refresh the verification status
                        LoadVerificationStatus();

                        // Close the modal
                        ScriptManager.RegisterStartupScript(this, GetType(), "CloseModal", "closeVerificationModal();", true);
                    }
                    else
                    {
                        ShowMessage("Failed to submit verification request. Please try again.", "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("An error occurred while submitting your request: " + ex.Message, "danger");
            }
        }

        private bool HasPendingOrRejectedVerificationRequest()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT COUNT(*) FROM VerificationRequests 
                               WHERE PhotographerID = @PhotographerID AND (Status = 'Pending' OR Status = 'Rejected')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhotographerID", photographerId);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private void ShowMessage(string message, string type)
        {
            string alertClass = "";
            string icon = "";

            switch (type)
            {
                case "success":
                    alertClass = "alert-success";
                    icon = "✅";
                    break;
                case "warning":
                    alertClass = "alert-warning";
                    icon = "⚠️";
                    break;
                case "danger":
                    alertClass = "alert-danger";
                    icon = "❌";
                    break;
                default:
                    alertClass = "alert-info";
                    icon = "ℹ️";
                    break;
            }

            string script = $@"
                var alertDiv = document.createElement('div');
                alertDiv.className = 'alert {alertClass}';
                alertDiv.innerHTML = '{icon} {message}';
                alertDiv.style.position = 'fixed';
                alertDiv.style.top = '20px';
                alertDiv.style.right = '20px';
                alertDiv.style.zIndex = '9999';
                alertDiv.style.maxWidth = '400px';
                document.body.appendChild(alertDiv);
                
                setTimeout(function() {{
                    alertDiv.remove();
                }}, 5000);
            ";

            ScriptManager.RegisterStartupScript(this, GetType(), "ShowMessage", script, true);
        }
    }
}