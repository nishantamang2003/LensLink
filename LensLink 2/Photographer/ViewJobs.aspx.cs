using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace LensLink_2.Photographer
{
    public partial class ViewJobs : System.Web.UI.Page
    {
        // Page size for pagination
        private const int PageSize = 10;

        // Connection string
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        // Current page property
        public int CurrentPage
        {
            get { return ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1; }
            set { ViewState["CurrentPage"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if photographer is logged in
                if (Session["PhotographerId"] == null)
                {
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                LoadJobs();
            }
        }

        private void LoadJobs()
        {
            try
            {
                // Get jobs from database
                var jobs = GetJobsFromDatabase();

                // Apply filters
                jobs = ApplyFilters(jobs);

                // Apply sorting
                jobs = ApplySorting(jobs);

                // Calculate pagination
                int totalJobs = jobs.Count;
                int totalPages = (int)Math.Ceiling((double)totalJobs / PageSize);

                // Get jobs for current page
                var pagedJobs = jobs
                    .Skip((CurrentPage - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();

                // Bind data
                rptJobs.DataSource = pagedJobs;
                rptJobs.DataBind();

                // Update jobs count
                lblJobsCount.Text = $"{totalJobs} job{(totalJobs != 1 ? "s" : "")} found";

                // Setup pagination
                SetupPagination(totalPages);

                // Show/hide no jobs panel
                pnlNoJobs.Visible = totalJobs == 0;
            }
            catch (Exception ex)
            {
                // Log error and show message
                ShowMessage("Error loading jobs: " + ex.Message, "danger");
            }
        }

        private List<JobListing> GetJobsFromDatabase()
        {
            List<JobListing> jobs = new List<JobListing>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            JobID,
                            JobTitle,
                            JobDescription,
                            Location,
                            Budget,
                            DatePosted,
                            PostedBy
                        FROM Jobs 
                        ORDER BY DatePosted DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                JobListing job = new JobListing
                                {
                                    JobId = Convert.ToInt32(reader["JobID"]),
                                    Title = reader["JobTitle"].ToString(),
                                    ClientName = reader["PostedBy"] != DBNull.Value ? reader["PostedBy"].ToString() : "Anonymous Client",
                                    Category = ExtractCategoryFromTitle(reader["JobTitle"].ToString()), // Extract category from title
                                    Budget = Convert.ToDecimal(reader["Budget"]),
                                    Location = reader["Location"].ToString(),
                                    EventDate = DateTime.Now.AddDays(30), // Default to 30 days from now since not in DB
                                    Duration = EstimateDurationFromBudget(Convert.ToDecimal(reader["Budget"])), // Estimate duration
                                    GuestCount = EstimateGuestCount(reader["JobTitle"].ToString()), // Estimate guest count
                                    UrgencyLevel = CalculateUrgencyLevel(Convert.ToDateTime(reader["DatePosted"])), // Calculate urgency
                                    DatePosted = Convert.ToDateTime(reader["DatePosted"]),
                                    Description = reader["JobDescription"].ToString(),
                                    Tags = GenerateTagsFromTitle(reader["JobTitle"].ToString()) // Generate tags from title
                                };

                                jobs.Add(job);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database error: " + ex.Message);
            }

            return jobs;
        }

        // Helper method to extract category from job title
        private string ExtractCategoryFromTitle(string title)
        {
            title = title.ToLower();

            if (title.Contains("wedding")) return "Wedding";
            if (title.Contains("portrait") || title.Contains("headshot")) return "Portrait";
            if (title.Contains("event") || title.Contains("party")) return "Event";
            if (title.Contains("corporate") || title.Contains("business")) return "Corporate";
            if (title.Contains("product")) return "Product";
            if (title.Contains("fashion") || title.Contains("model")) return "Fashion";
            if (title.Contains("real estate") || title.Contains("property")) return "Real Estate";

            return "General"; // Default category
        }

        // Helper method to estimate duration based on budget
        private int EstimateDurationFromBudget(decimal budget)
        {
            if (budget < 500) return 2;
            if (budget < 1000) return 4;
            if (budget < 2000) return 6;
            if (budget < 5000) return 8;
            return 10;
        }

        // Helper method to estimate guest count from title
        private int EstimateGuestCount(string title)
        {
            title = title.ToLower();

            if (title.Contains("wedding")) return 100;
            if (title.Contains("corporate") || title.Contains("business")) return 50;
            if (title.Contains("party") || title.Contains("event")) return 75;
            if (title.Contains("portrait") || title.Contains("headshot")) return 1;

            return 25; // Default
        }

        // Helper method to calculate urgency based on post date
        private string CalculateUrgencyLevel(DateTime datePosted)
        {
            TimeSpan timeSincePosted = DateTime.Now - datePosted;

            if (timeSincePosted.TotalDays <= 1) return "High";
            if (timeSincePosted.TotalDays <= 7) return "Medium";
            return "Low";
        }

        // Helper method to generate tags from title
        private List<string> GenerateTagsFromTitle(string title)
        {
            List<string> tags = new List<string>();
            title = title.ToLower();

            // Common photography keywords
            if (title.Contains("outdoor")) tags.Add("Outdoor");
            if (title.Contains("indoor")) tags.Add("Indoor");
            if (title.Contains("studio")) tags.Add("Studio");
            if (title.Contains("natural")) tags.Add("Natural Light");
            if (title.Contains("professional")) tags.Add("Professional");
            if (title.Contains("creative")) tags.Add("Creative");
            if (title.Contains("candid")) tags.Add("Candid");
            if (title.Contains("posed")) tags.Add("Posed");
            if (title.Contains("digital")) tags.Add("Digital");
            if (title.Contains("film")) tags.Add("Film");

            // Category-based tags
            string category = ExtractCategoryFromTitle(title);
            tags.Add(category);

            if (tags.Count == 0)
            {
                tags.Add("Photography");
            }

            return tags;
        }

        private List<JobListing> ApplyFilters(List<JobListing> jobs)
        {
            // Apply search filter
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string searchTerm = txtSearch.Text.ToLower();
                jobs = jobs.Where(j =>
                    j.Title.ToLower().Contains(searchTerm) ||
                    j.ClientName.ToLower().Contains(searchTerm) ||
                    j.Location.ToLower().Contains(searchTerm) ||
                    j.Description.ToLower().Contains(searchTerm)
                ).ToList();
            }

            // Apply category filter
            if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
            {
                jobs = jobs.Where(j => j.Category == ddlCategory.SelectedValue).ToList();
            }

            // Apply budget filter
            if (!string.IsNullOrEmpty(ddlBudget.SelectedValue))
            {
                var budgetRange = ddlBudget.SelectedValue;
                jobs = FilterByBudget(jobs, budgetRange);
            }

            // Apply location filter
            if (!string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                string location = txtLocation.Text.ToLower();
                jobs = jobs.Where(j => j.Location.ToLower().Contains(location)).ToList();
            }

            return jobs;
        }

        private List<JobListing> FilterByBudget(List<JobListing> jobs, string budgetRange)
        {
            switch (budgetRange)
            {
                case "0-500":
                    return jobs.Where(j => j.Budget >= 0 && j.Budget <= 500).ToList();
                case "500-1000":
                    return jobs.Where(j => j.Budget > 500 && j.Budget <= 1000).ToList();
                case "1000-2500":
                    return jobs.Where(j => j.Budget > 1000 && j.Budget <= 2500).ToList();
                case "2500-5000":
                    return jobs.Where(j => j.Budget > 2500 && j.Budget <= 5000).ToList();
                case "5000+":
                    return jobs.Where(j => j.Budget > 5000).ToList();
                default:
                    return jobs;
            }
        }

        private List<JobListing> ApplySorting(List<JobListing> jobs)
        {
            switch (ddlSort.SelectedValue)
            {
                case "DatePosted":
                    return jobs.OrderByDescending(j => j.DatePosted).ToList();
                case "Budget":
                    return jobs.OrderByDescending(j => j.Budget).ToList();
                case "Deadline":
                    return jobs.OrderBy(j => j.EventDate).ToList();
                case "Distance":
                    // In a real application, you would calculate distance based on photographer's location
                    return jobs.OrderBy(j => j.Location).ToList();
                default:
                    return jobs.OrderByDescending(j => j.DatePosted).ToList();
            }
        }

        private void SetupPagination(int totalPages)
        {
            var pages = new List<PageInfo>();

            // Add page numbers (show max 5 pages)
            int startPage = Math.Max(1, CurrentPage - 2);
            int endPage = Math.Min(totalPages, startPage + 4);

            if (endPage - startPage < 4)
            {
                startPage = Math.Max(1, endPage - 4);
            }

            for (int i = startPage; i <= endPage; i++)
            {
                pages.Add(new PageInfo { PageNumber = i });
            }

            rptPagination.DataSource = pages;
            rptPagination.DataBind();

            // Enable/disable navigation buttons
            lnkPrevious.Enabled = CurrentPage > 1;
            lnkNext.Enabled = CurrentPage < totalPages;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentPage = 1; // Reset to first page
            LoadJobs();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all filters
            txtSearch.Text = "";
            ddlCategory.SelectedIndex = 0;
            ddlBudget.SelectedIndex = 0;
            txtLocation.Text = "";
            ddlSort.SelectedIndex = 0;
            CurrentPage = 1;

            LoadJobs();
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentPage = 1; // Reset to first page
            LoadJobs();
        }

        protected void lnkPrevious_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                LoadJobs();
            }
        }

        protected void lnkNext_Click(object sender, EventArgs e)
        {
            // Calculate total pages for validation
            var totalJobs = GetJobsFromDatabase().Count;
            var totalPages = (int)Math.Ceiling((double)totalJobs / PageSize);

            if (CurrentPage < totalPages)
            {
                CurrentPage++;
                LoadJobs();
            }
        }

        protected void lnkPage_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            CurrentPage = Convert.ToInt32(btn.CommandArgument);
            LoadJobs();
        }

        protected string GetTimeAgo(DateTime datePosted)
        {
            TimeSpan timeAgo = DateTime.Now - datePosted;

            if (timeAgo.TotalMinutes < 60)
                return $"{(int)timeAgo.TotalMinutes} minutes ago";
            else if (timeAgo.TotalHours < 24)
                return $"{(int)timeAgo.TotalHours} hours ago";
            else if (timeAgo.TotalDays < 30)
                return $"{(int)timeAgo.TotalDays} days ago";
            else
                return datePosted.ToString("MMM dd, yyyy");
        }

        public int GetCurrentPage()
        {
            return CurrentPage;
        }

        private void ShowMessage(string message, string type)
        {
            // Implement your message display logic here
            // This could be a label, alert, or notification system

            // For now, you can add a literal control or use ClientScript for alerts
            string script = $"alert('{message.Replace("'", "\\'")}');";
            ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);
        }

        [System.Web.Services.WebMethod]
        public static object GetJobDetails(int jobId)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            JobID,
                            JobTitle,
                            JobDescription,
                            Location,
                            Budget,
                            DatePosted,
                            PostedBy
                        FROM Jobs 
                        WHERE JobID = @JobId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobId", jobId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var job = new
                                {
                                    JobId = Convert.ToInt32(reader["JobID"]),
                                    Title = reader["JobTitle"].ToString(),
                                    ClientName = reader["PostedBy"] != DBNull.Value ? reader["PostedBy"].ToString() : "Anonymous Client",
                                    Category = ExtractCategoryFromTitleStatic(reader["JobTitle"].ToString()),
                                    Budget = Convert.ToDecimal(reader["Budget"]),
                                    Location = reader["Location"].ToString(),
                                    EventDate = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd"), // Format date as string
                                    Duration = EstimateDurationFromBudgetStatic(Convert.ToDecimal(reader["Budget"])),
                                    GuestCount = EstimateGuestCountStatic(reader["JobTitle"].ToString()),
                                    UrgencyLevel = CalculateUrgencyLevelStatic(Convert.ToDateTime(reader["DatePosted"])),
                                    DatePosted = Convert.ToDateTime(reader["DatePosted"]).ToString("yyyy-MM-dd"), // Format date as string
                                    Description = reader["JobDescription"].ToString(),
                                    Tags = GenerateTagsFromTitleStatic(reader["JobTitle"].ToString())
                                };

                                return job;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error
                System.Diagnostics.Debug.WriteLine("Error getting job details: " + ex.Message);
            }

            return null;
        }

        [System.Web.Services.WebMethod]
        public static object SubmitJobApplication(int jobId, string message)
        {
            try
            {
                // Get photographer ID from session
                if (HttpContext.Current.Session["PhotographerId"] == null)
                {
                    return new { success = false, message = "Please login to apply for jobs." };
                }

                int photographerId = Convert.ToInt32(HttpContext.Current.Session["PhotographerId"]);
                string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if photographer already applied for this job
                    string checkQuery = "SELECT COUNT(*) FROM JobApplications WHERE JobID = @JobId AND PhotographerID = @PhotographerId";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@JobId", jobId);
                        checkCmd.Parameters.AddWithValue("@PhotographerId", photographerId);

                        int existingApplications = (int)checkCmd.ExecuteScalar();
                        if (existingApplications > 0)
                        {
                            return new { success = false, message = "You have already applied for this job." };
                        }
                    }

                    // Get ClientID from Jobs table
                    int clientId = 0;
                    string getClientQuery = "SELECT PostedByUserID FROM Jobs WHERE JobID = @JobId";
                    using (SqlCommand getClientCmd = new SqlCommand(getClientQuery, conn))
                    {
                        getClientCmd.Parameters.AddWithValue("@JobId", jobId);
                        object result = getClientCmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            // If PostedByUserID is not available, use a default or get from PostedBy
                            clientId = 1; // Default client ID - you may need to adjust this
                        }
                        else
                        {
                            clientId = Convert.ToInt32(result);
                        }
                    }

                    // Insert job application
                    string insertQuery = @"
                        INSERT INTO JobApplications (JobID, PhotographerID, ClientID, ApplicationDate, Status, Message, IsRead)
                        VALUES (@JobId, @PhotographerId, @ClientId, GETDATE(), 'Pending', @Message, 0)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@JobId", jobId);
                        insertCmd.Parameters.AddWithValue("@PhotographerId", photographerId);
                        insertCmd.Parameters.AddWithValue("@ClientId", clientId);
                        insertCmd.Parameters.AddWithValue("@Message", message);

                        int rowsAffected = insertCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return new { success = true, message = "Application submitted successfully!" };
                        }
                        else
                        {
                            return new { success = false, message = "Failed to submit application. Please try again." };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error
                System.Diagnostics.Debug.WriteLine("Error submitting job application: " + ex.Message);
                return new { success = false, message = "An error occurred while submitting your application." };
            }
        }

        // Static versions of helper methods for web method
        private static string ExtractCategoryFromTitleStatic(string title)
        {
            title = title.ToLower();

            if (title.Contains("wedding")) return "Wedding";
            if (title.Contains("portrait") || title.Contains("headshot")) return "Portrait";
            if (title.Contains("event") || title.Contains("party")) return "Event";
            if (title.Contains("corporate") || title.Contains("business")) return "Corporate";
            if (title.Contains("product")) return "Product";
            if (title.Contains("fashion") || title.Contains("model")) return "Fashion";
            if (title.Contains("real estate") || title.Contains("property")) return "Real Estate";

            return "General";
        }

        private static int EstimateDurationFromBudgetStatic(decimal budget)
        {
            if (budget < 500) return 2;
            if (budget < 1000) return 4;
            if (budget < 2000) return 6;
            if (budget < 5000) return 8;
            return 10;
        }

        private static int EstimateGuestCountStatic(string title)
        {
            title = title.ToLower();

            if (title.Contains("wedding")) return 100;
            if (title.Contains("corporate") || title.Contains("business")) return 50;
            if (title.Contains("party") || title.Contains("event")) return 75;
            if (title.Contains("portrait") || title.Contains("headshot")) return 1;

            return 25;
        }

        private static string CalculateUrgencyLevelStatic(DateTime datePosted)
        {
            TimeSpan timeSincePosted = DateTime.Now - datePosted;

            if (timeSincePosted.TotalDays <= 1) return "High";
            if (timeSincePosted.TotalDays <= 7) return "Medium";
            return "Low";
        }

        private static List<string> GenerateTagsFromTitleStatic(string title)
        {
            List<string> tags = new List<string>();
            title = title.ToLower();

            if (title.Contains("outdoor")) tags.Add("Outdoor");
            if (title.Contains("indoor")) tags.Add("Indoor");
            if (title.Contains("studio")) tags.Add("Studio");
            if (title.Contains("natural")) tags.Add("Natural Light");
            if (title.Contains("professional")) tags.Add("Professional");
            if (title.Contains("creative")) tags.Add("Creative");
            if (title.Contains("candid")) tags.Add("Candid");
            if (title.Contains("posed")) tags.Add("Posed");
            if (title.Contains("digital")) tags.Add("Digital");
            if (title.Contains("film")) tags.Add("Film");

            string category = ExtractCategoryFromTitleStatic(title);
            tags.Add(category);

            if (tags.Count == 0)
            {
                tags.Add("Photography");
            }

            return tags;
        }
    }

    // Helper classes (keeping the same structure for compatibility with the UI)
    public class JobListing
    {
        public int JobId { get; set; }
        public string Title { get; set; }
        public string ClientName { get; set; }
        public string Category { get; set; }
        public decimal Budget { get; set; }
        public string Location { get; set; }
        public DateTime EventDate { get; set; }
        public int Duration { get; set; }
        public int GuestCount { get; set; }
        public string UrgencyLevel { get; set; }
        public DateTime DatePosted { get; set; }
        public string Description { get; set; }
        public List<string> Tags { get; set; }
    }

    public class PageInfo
    {
        public int PageNumber { get; set; }
    }
}