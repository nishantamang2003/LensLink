using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LensLink_2.Client
{
    public partial class PostJobs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("PostJobs: Page_Load started");

                // Check if user is logged in and is a client
                if (!Login.IsUserLoggedIn())
                {
                    Debug.WriteLine("PostJobs: User not logged in, redirecting");
                    Response.Redirect("~/Login.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                string userType = Login.GetCurrentUserType();
                if (userType.ToLower() != "client")
                {
                    Debug.WriteLine($"PostJobs: Access denied. User type '{userType}' is not 'client'");
                    Response.Redirect("~/Login.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (!IsPostBack)
                {
                    SetMinimumDate();
                    LoadUserDefaults();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error in Page_Load: {ex.Message}");
                ShowMessage("An error occurred while loading the page. Please try again.", "error");
            }
        }

        private void SetMinimumDate()
        {
            try
            {
                // Set minimum date to today
                txtEventDate.Attributes.Add("min", DateTime.Now.ToString("yyyy-MM-dd"));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error setting minimum date: {ex.Message}");
            }
        }

        private void LoadUserDefaults()
        {
            try
            {
                // Set default contact method
                ddlContactMethod.SelectedValue = "Platform";

                Debug.WriteLine("PostJobs: User defaults loaded successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error loading user defaults: {ex.Message}");
            }
        }

        protected void btnPostJob_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("PostJobs: Post Job button clicked");

                // Validate the form - only validate required fields that exist in Jobs table
                if (!ValidateRequiredFields())
                {
                    ShowMessage("Please fill in all required fields correctly.", "error");
                    return;
                }

                // Check terms agreement
                if (!chkTerms.Checked)
                {
                    ShowMessage("Please agree to the Terms of Service to continue.", "error");
                    return;
                }

                // Validate event date is not in the past (if provided)
                if (!string.IsNullOrEmpty(txtEventDate.Text))
                {
                    DateTime eventDate;
                    if (DateTime.TryParse(txtEventDate.Text, out eventDate))
                    {
                        if (eventDate < DateTime.Today)
                        {
                            ShowMessage("Event date cannot be in the past.", "error");
                            return;
                        }
                    }
                }

                // Save the job posting
                if (SaveJobPosting())
                {
                    ShowMessage("Job posted successfully! Photographers will be able to view and apply for your job.", "success");
                    ClearForm();
                }
                else
                {
                    ShowMessage("There was an error posting your job. Please try again.", "error");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error in btnPostJob_Click: {ex.Message}");
                ShowMessage("An error occurred while posting your job. Please try again.", "error");
            }
        }

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("PostJobs: Save Draft button clicked");

                // For draft, we'll store in the same table but indicate it's a draft in description
                if (string.IsNullOrWhiteSpace(txtJobTitle.Text))
                {
                    ShowMessage("Job title is required to save as draft.", "error");
                    return;
                }

                // Save as draft (we'll prefix the title with [DRAFT])
                if (SaveJobPosting(true))
                {
                    ShowMessage("Job saved as draft successfully! You can complete and post it later.", "success");
                }
                else
                {
                    ShowMessage("There was an error saving your draft. Please try again.", "error");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error in btnSaveDraft_Click: {ex.Message}");
                ShowMessage("An error occurred while saving your draft. Please try again.", "error");
            }
        }

        private bool ValidateRequiredFields()
        {
            // Check all required fields that map to Jobs table and form fields
            if (string.IsNullOrWhiteSpace(txtJobTitle.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
                return false;

            // Budget validation
            decimal budget = 0;
            if (string.IsNullOrWhiteSpace(txtBudget.Text) || !decimal.TryParse(txtBudget.Text, out budget) || budget <= 0)
                return false;

            // New required field validations
            if (ddlCategory.SelectedIndex == 0 || string.IsNullOrEmpty(ddlCategory.SelectedValue))
                return false;

            if (string.IsNullOrWhiteSpace(txtEventDate.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtStartTime.Text))
                return false;

            if (ddlDuration.SelectedIndex == 0 || string.IsNullOrEmpty(ddlDuration.SelectedValue))
                return false;

            if (ddlBudgetType.SelectedIndex == 0 || string.IsNullOrEmpty(ddlBudgetType.SelectedValue))
                return false;

            return true;
        }

        private bool SaveJobPosting(bool isDraft = false)
        {
            try
            {
                Debug.WriteLine($"PostJobs: Saving job posting as {(isDraft ? "draft" : "active")}");

                // Get current user info
                string postedBy = GetCurrentUserName(); // Use custom method to get username
                if (string.IsNullOrEmpty(postedBy))
                {
                    postedBy = "User_" + Login.GetCurrentUserID().ToString(); // Fallback with UserID
                }

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO Jobs (
                            JobTitle, JobDescription, Location, Budget, DatePosted, PostedBy
                        ) VALUES (
                            @JobTitle, @JobDescription, @Location, @Budget, @DatePosted, @PostedBy
                        )";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Build job title (add DRAFT prefix if it's a draft)
                        string jobTitle = isDraft ? "[DRAFT] " + txtJobTitle.Text.Trim() : txtJobTitle.Text.Trim();

                        // Build comprehensive job description from all form fields
                        string jobDescription = BuildJobDescription(isDraft);

                        // Add parameters
                        cmd.Parameters.AddWithValue("@JobTitle", jobTitle);
                        cmd.Parameters.AddWithValue("@JobDescription", jobDescription);
                        cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());

                        // Handle budget
                        decimal budget = 0;
                        if (!string.IsNullOrEmpty(txtBudget.Text))
                        {
                            decimal.TryParse(txtBudget.Text, out budget);
                        }
                        cmd.Parameters.AddWithValue("@Budget", budget);

                        cmd.Parameters.AddWithValue("@DatePosted", DateTime.Now);
                        cmd.Parameters.AddWithValue("@PostedBy", postedBy);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        Debug.WriteLine($"PostJobs: {rowsAffected} row(s) inserted");
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error in SaveJobPosting: {ex.Message}");
                Debug.WriteLine($"PostJobs: Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        private string BuildJobDescription(bool isDraft)
        {
            try
            {
                var description = new System.Text.StringBuilder();

                // Add main description
                if (!string.IsNullOrEmpty(txtDescription.Text))
                {
                    description.AppendLine(txtDescription.Text.Trim());
                    description.AppendLine();
                }

                // Add category if selected
                if (ddlCategory.SelectedIndex > 0)
                {
                    description.AppendLine($"Category: {ddlCategory.SelectedItem.Text}");
                }

                // Add event details if provided
                if (!string.IsNullOrEmpty(txtEventDate.Text))
                {
                    description.AppendLine($"Event Date: {txtEventDate.Text}");
                }

                if (!string.IsNullOrEmpty(txtStartTime.Text))
                {
                    description.AppendLine($"Start Time: {txtStartTime.Text}");
                }

                if (ddlDuration.SelectedIndex > 0)
                {
                    description.AppendLine($"Duration: {ddlDuration.SelectedItem.Text}");
                }

                // Add budget information
                if (ddlBudgetType.SelectedIndex > 0)
                {
                    description.AppendLine($"Budget Type: {ddlBudgetType.SelectedItem.Text}");
                }

                // Add requirements if provided
                if (!string.IsNullOrEmpty(txtRequirements.Text))
                {
                    description.AppendLine();
                    description.AppendLine("Special Requirements:");
                    description.AppendLine(txtRequirements.Text.Trim());
                }

                // Add deliverables info
                if (ddlPhotoCount.SelectedIndex > 0)
                {
                    description.AppendLine($"Expected Photos: {ddlPhotoCount.SelectedItem.Text}");
                }

                if (ddlDeliveryTime.SelectedIndex > 0)
                {
                    description.AppendLine($"Delivery Timeline: {ddlDeliveryTime.SelectedItem.Text}");
                }

                // Add contact preference
                if (ddlContactMethod.SelectedIndex >= 0)
                {
                    description.AppendLine($"Preferred Contact: {ddlContactMethod.SelectedItem.Text}");
                }

                // Add additional notes if provided
                if (!string.IsNullOrEmpty(txtAdditionalNotes.Text))
                {
                    description.AppendLine();
                    description.AppendLine("Additional Notes:");
                    description.AppendLine(txtAdditionalNotes.Text.Trim());
                }

                // Add draft indicator
                if (isDraft)
                {
                    description.AppendLine();
                    description.AppendLine("*** This is a draft posting - not yet active ***");
                }

                return description.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error building job description: {ex.Message}");
                return txtDescription.Text ?? "Job description not available.";
            }
        }

        private void ClearForm()
        {
            try
            {
                Debug.WriteLine("PostJobs: Clearing form");

                // Clear all form fields
                txtJobTitle.Text = string.Empty;
                ddlCategory.SelectedIndex = 0;
                txtDescription.Text = string.Empty;
                txtLocation.Text = string.Empty;
                txtEventDate.Text = string.Empty;
                txtStartTime.Text = string.Empty;
                ddlDuration.SelectedIndex = 0;
                ddlBudgetType.SelectedIndex = 0;
                txtBudget.Text = string.Empty;
                txtRequirements.Text = string.Empty;
                ddlPhotoCount.SelectedIndex = 0;
                ddlDeliveryTime.SelectedIndex = 0;
                ddlContactMethod.SelectedValue = "Platform";
                txtAdditionalNotes.Text = string.Empty;
                chkTerms.Checked = false;

                Debug.WriteLine("PostJobs: Form cleared successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error clearing form: {ex.Message}");
            }
        }

        private void ShowMessage(string message, string messageType)
        {
            try
            {
                pnlMessage.Visible = true;
                lblMessage.Text = message;

                // Set CSS class based on message type
                if (messageType == "success")
                {
                    pnlMessage.CssClass = "alert alert-success";
                }
                else if (messageType == "error")
                {
                    pnlMessage.CssClass = "alert alert-danger";
                }
                else
                {
                    pnlMessage.CssClass = "alert alert-info";
                }

                Debug.WriteLine($"PostJobs: Message displayed - Type: {messageType}, Message: {message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error showing message: {ex.Message}");
            }
        }

        // Custom validation methods
        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                // Add client-side validation scripts
                RegisterClientScripts();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error in Page_PreRender: {ex.Message}");
            }
        }

        private void RegisterClientScripts()
        {
            try
            {
                string script = @"
                    function validateEventDate() {
                        var eventDate = document.getElementById('" + txtEventDate.ClientID + @"').value;
                        if (eventDate) {
                            var today = new Date().toISOString().split('T')[0];
                            if (eventDate < today) {
                                alert('Event date cannot be in the past.');
                                return false;
                            }
                        }
                        return true;
                    }
                    
                    function validateRequiredFields() {
                        var title = document.getElementById('" + txtJobTitle.ClientID + @"').value.trim();
                        var description = document.getElementById('" + txtDescription.ClientID + @"').value.trim();
                        var location = document.getElementById('" + txtLocation.ClientID + @"').value.trim();
                        var budget = document.getElementById('" + txtBudget.ClientID + @"').value.trim();
                        var category = document.getElementById('" + ddlCategory.ClientID + @"').value;
                        var eventDate = document.getElementById('" + txtEventDate.ClientID + @"').value;
                        var startTime = document.getElementById('" + txtStartTime.ClientID + @"').value;
                        var duration = document.getElementById('" + ddlDuration.ClientID + @"').value;
                        var budgetType = document.getElementById('" + ddlBudgetType.ClientID + @"').value;
                        
                        if (!title) {
                            alert('Job title is required.');
                            return false;
                        }
                        if (!description) {
                            alert('Job description is required.');
                            return false;
                        }
                        if (!location) {
                            alert('Location is required.');
                            return false;
                        }
                        if (!budget || isNaN(budget) || parseFloat(budget) <= 0) {
                            alert('A valid budget amount is required.');
                            return false;
                        }
                        if (!category) {
                            alert('Please select a photography category.');
                            return false;
                        }
                        if (!eventDate) {
                            alert('Event date is required.');
                            return false;
                        }
                        if (!startTime) {
                            alert('Start time is required.');
                            return false;
                        }
                        if (!duration) {
                            alert('Duration is required.');
                            return false;
                        }
                        if (!budgetType) {
                            alert('Budget type is required.');
                            return false;
                        }
                        return true;
                    }
                    
                    function validateForm() {
                        return validateRequiredFields() && validateEventDate();
                    }
                ";

                ClientScript.RegisterClientScriptBlock(this.GetType(), "ValidationScripts", script, true);

                // Add validation to post job button
                btnPostJob.Attributes.Add("onclick", "return validateForm();");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error registering client scripts: {ex.Message}");
            }
        }

        // Helper method to get current username
        private string GetCurrentUserName()
        {
            try
            {
                // Method 1: Try to get from session if you store username there
                if (Session["Username"] != null)
                {
                    return Session["Username"].ToString();
                }

                // Method 2: Try to get from Login class if it has a method for email/username
                int userId = Login.GetCurrentUserID();
                if (userId > 0)
                {
                    return GetUsernameFromDatabase(userId);
                }

                // Method 3: Fallback to UserID as string
                return "User_" + userId.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error getting username: {ex.Message}");
                return "Unknown User";
            }
        }

        // Helper method to get username from database
        private string GetUsernameFromDatabase(int userId)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Adjust table and column names according to your user table structure
                    string query = "SELECT Email FROM Users WHERE UserID = @UserID"; // or Username, Name, etc.

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        conn.Open();

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            return result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error getting username from database: {ex.Message}");
            }

            return "User_" + userId.ToString();
        }

        // Method to load job data for editing (if implementing edit functionality later)
        private void LoadJobForEdit(int jobId)
        {
            try
            {
                Debug.WriteLine($"PostJobs: Loading job for edit - ID: {jobId}");

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT * FROM Jobs 
                        WHERE JobID = @JobID AND PostedBy = @PostedBy";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        cmd.Parameters.AddWithValue("@PostedBy", GetCurrentUserName());

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate basic fields
                                string jobTitle = reader["JobTitle"].ToString();
                                if (jobTitle.StartsWith("[DRAFT] "))
                                {
                                    jobTitle = jobTitle.Substring(8); // Remove draft prefix
                                }
                                txtJobTitle.Text = jobTitle;
                                txtLocation.Text = reader["Location"].ToString();
                                txtBudget.Text = reader["Budget"].ToString();

                                // Try to parse the description back to form fields
                                // This is basic parsing - you might want to improve this
                                string fullDescription = reader["JobDescription"].ToString();
                                ParseJobDescription(fullDescription);

                                Debug.WriteLine("PostJobs: Job data loaded for editing successfully");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error loading job for edit: {ex.Message}");
                ShowMessage("Error loading job data. Please try again.", "error");
            }
        }

        private void ParseJobDescription(string fullDescription)
        {
            try
            {
                // Basic parsing of the description to populate form fields
                // This is a simple implementation - you might want to enhance it
                var lines = fullDescription.Split('\n');
                bool inMainDescription = true;
                var mainDesc = new System.Text.StringBuilder();

                foreach (var line in lines)
                {
                    string trimmedLine = line.Trim();

                    if (trimmedLine.StartsWith("Category:"))
                    {
                        inMainDescription = false;
                        // Try to set category
                        string categoryText = trimmedLine.Substring(9).Trim();
                        foreach (ListItem item in ddlCategory.Items)
                        {
                            if (item.Text.Contains(categoryText))
                            {
                                ddlCategory.SelectedValue = item.Value;
                                break;
                            }
                        }
                    }
                    else if (trimmedLine.StartsWith("Event Date:"))
                    {
                        inMainDescription = false;
                        // Try to parse date
                        string dateText = trimmedLine.Substring(11).Trim();
                        DateTime eventDate;
                        if (DateTime.TryParse(dateText, out eventDate))
                        {
                            txtEventDate.Text = eventDate.ToString("yyyy-MM-dd");
                        }
                    }
                    else if (inMainDescription && !string.IsNullOrEmpty(trimmedLine))
                    {
                        mainDesc.AppendLine(trimmedLine);
                    }
                }

                txtDescription.Text = mainDesc.ToString().Trim();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PostJobs: Error parsing job description: {ex.Message}");
                // If parsing fails, just put the whole description in the main field
                txtDescription.Text = fullDescription;
            }
        }
    }
}