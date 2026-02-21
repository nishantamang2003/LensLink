using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace LensLink_2.Client
{
    public partial class ViewJobs : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadJobs();
                LoadJobCategories();
                LoadJobTypes();
            }
        }

        private void LoadJobs()
        {
            try
            {
                DataTable jobsData = GetJobsFromDatabase();
                RepeaterJobs.DataSource = jobsData;
                RepeaterJobs.DataBind();

                LabelJobCount.Text = $"Showing {jobsData.Rows.Count} jobs";

                if (jobsData.Rows.Count == 0)
                {
                    LabelMessage.Text = "No jobs available at the moment.";
                    LabelMessage.CssClass = "alert alert-info";
                    LabelMessage.Visible = true;
                }
            }
            catch (Exception ex)
            {
                // Log error and show user-friendly message
                LabelMessage.Text = "Sorry, we're having trouble loading jobs right now. Please try again later.";
                LabelMessage.CssClass = "alert alert-danger";
                LabelMessage.Visible = true;
            }
        }

        private DataTable GetJobsFromDatabase()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    JobID,
                    JobTitle as Title,
                    JobDescription as Description,
                    Location,
                    Budget as Salary,
                    DatePosted,
                    PostedBy as CompanyName,
                    'Full-time' as JobType
                FROM Jobs 
                ORDER BY DatePosted DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        private void LoadJobCategories()
        {
            DropDownCategory.Items.Clear();
            DropDownCategory.Items.Add(new ListItem("All Categories", ""));

            try
            {
                // Load categories from database if you have a categories table
                // For now, using static categories
                DropDownCategory.Items.Add(new ListItem("Technology", "Technology"));
                DropDownCategory.Items.Add(new ListItem("Design", "Design"));
                DropDownCategory.Items.Add(new ListItem("Marketing", "Marketing"));
                DropDownCategory.Items.Add(new ListItem("Sales", "Sales"));
                DropDownCategory.Items.Add(new ListItem("Finance", "Finance"));
                DropDownCategory.Items.Add(new ListItem("Human Resources", "HR"));
            }
            catch (Exception ex)
            {
                // Handle error silently for dropdown loading
            }
        }

        private void LoadJobTypes()
        {
            DropDownJobType.Items.Clear();
            DropDownJobType.Items.Add(new ListItem("All Types", ""));
            DropDownJobType.Items.Add(new ListItem("Full-time", "Full-time"));
            DropDownJobType.Items.Add(new ListItem("Part-time", "Part-time"));
            DropDownJobType.Items.Add(new ListItem("Contract", "Contract"));
            DropDownJobType.Items.Add(new ListItem("Remote", "Remote"));
        }

        protected void ButtonSearch_Click(object sender, EventArgs e)
        {
            SearchJobs();
        }

        protected void ButtonClear_Click(object sender, EventArgs e)
        {
            TextBoxSearch.Text = "";
            DropDownCategory.SelectedIndex = 0;
            DropDownJobType.SelectedIndex = 0;
            TextBoxLocation.Text = "";
            LoadJobs();
        }

        private void SearchJobs()
        {
            try
            {
                string searchTerm = TextBoxSearch.Text.Trim();
                string selectedJobType = DropDownJobType.SelectedValue;
                string location = TextBoxLocation.Text.Trim();

                DataTable filteredJobs = GetFilteredJobsFromDatabase(searchTerm, selectedJobType, location);

                RepeaterJobs.DataSource = filteredJobs;
                RepeaterJobs.DataBind();

                LabelJobCount.Text = $"Showing {filteredJobs.Rows.Count} jobs";

                if (filteredJobs.Rows.Count == 0)
                {
                    LabelMessage.Text = "No jobs found matching your search criteria.";
                    LabelMessage.CssClass = "alert alert-info";
                    LabelMessage.Visible = true;
                }
                else
                {
                    LabelMessage.Visible = false;
                }
            }
            catch (Exception ex)
            {
                LabelMessage.Text = "Error occurred while searching. Please try again.";
                LabelMessage.CssClass = "alert alert-danger";
                LabelMessage.Visible = true;
            }
        }

        private DataTable GetFilteredJobsFromDatabase(string searchTerm, string jobType, string location)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    JobID,
                    JobTitle as Title,
                    JobDescription as Description,
                    Location,
                    Budget as Salary,
                    DatePosted,
                    PostedBy as CompanyName,
                    'Full-time' as JobType
                FROM Jobs 
                WHERE 1=1";

            List<SqlParameter> parameters = new List<SqlParameter>();

            // Add search term filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " AND (JobTitle LIKE @SearchTerm OR JobDescription LIKE @SearchTerm)";
                parameters.Add(new SqlParameter("@SearchTerm", $"%{searchTerm}%"));
            }

            // Add location filter
            if (!string.IsNullOrEmpty(location))
            {
                query += " AND Location LIKE @Location";
                parameters.Add(new SqlParameter("@Location", $"%{location}%"));
            }

            // Note: JobType filter would require adding a JobType column to your database
            // For now, we'll skip this filter since it's not in your current schema

            query += " ORDER BY DatePosted DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameters
                    foreach (SqlParameter param in parameters)
                    {
                        cmd.Parameters.Add(param);
                    }

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        protected string GetTimeAgo(object postedDate)
        {
            if (postedDate == null || postedDate == DBNull.Value)
                return "Unknown";

            DateTime posted = Convert.ToDateTime(postedDate);
            TimeSpan timeDiff = DateTime.Now - posted;

            if (timeDiff.Days > 0)
                return $"{timeDiff.Days} day{(timeDiff.Days > 1 ? "s" : "")} ago";
            else if (timeDiff.Hours > 0)
                return $"{timeDiff.Hours} hour{(timeDiff.Hours > 1 ? "s" : "")} ago";
            else
                return "Just posted";
        }

        protected string FormatSalary(object budget)
        {
            if (budget == null || budget == DBNull.Value)
                return "Negotiable";

            decimal budgetValue = Convert.ToDecimal(budget);
            return $"${budgetValue:N0}";
        }

        protected void RepeaterJobs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                int jobId = Convert.ToInt32(e.CommandArgument);
                LoadJobForView(jobId);
            }
            else if (e.CommandName == "EditJob")
            {
                int jobId = Convert.ToInt32(e.CommandArgument);
                LoadJobForEdit(jobId);
            }
            else if (e.CommandName == "ViewApplications")
            {
                int jobId = Convert.ToInt32(e.CommandArgument);
                LoadJobApplications(jobId);
            }
        }

        private void LoadJobForView(int jobId)
        {
            try
            {
                string query = @"
                    SELECT JobID, JobTitle, JobDescription, Location, Budget, PostedBy, DatePosted 
                    FROM Jobs 
                    WHERE JobID = @JobID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                LabelViewJobID.Text = reader["JobID"].ToString();
                                LabelViewTitle.Text = reader["JobTitle"].ToString();
                                LabelViewDescription.Text = reader["JobDescription"].ToString();
                                LabelViewLocation.Text = reader["Location"].ToString();
                                LabelViewBudget.Text = FormatSalary(reader["Budget"]);
                                LabelViewPostedBy.Text = string.IsNullOrEmpty(reader["PostedBy"].ToString()) ? "Not specified" : reader["PostedBy"].ToString();
                                LabelViewCompany.Text = string.IsNullOrEmpty(reader["PostedBy"].ToString()) ? "Company Name" : reader["PostedBy"].ToString();

                                if (reader["DatePosted"] != DBNull.Value)
                                {
                                    DateTime postedDate = Convert.ToDateTime(reader["DatePosted"]);
                                    LabelViewDatePosted.Text = postedDate.ToString("MMM dd, yyyy") + " (" + GetTimeAgo(postedDate) + ")";
                                }
                                else
                                {
                                    LabelViewDatePosted.Text = "Date not available";
                                }

                                // Store the JobID for potential edit action
                                ViewState["CurrentViewJobID"] = jobId;

                                // Show the view modal using JavaScript
                                ScriptManager.RegisterStartupScript(this, GetType(), "ShowViewModal",
                                    "var modal = new bootstrap.Modal(document.getElementById('viewJobModal')); modal.show();", true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LabelMessage.Text = "Error loading job details.";
                LabelMessage.CssClass = "alert alert-danger";
                LabelMessage.Visible = true;
            }
        }

        // UPDATED METHOD: Load Job Applications with better debugging
        private void LoadJobApplications(int jobId)
        {
            try
            {
                // First, get job details for the modal header
                string jobQuery = "SELECT JobTitle FROM Jobs WHERE JobID = @JobID";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(jobQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            LabelApplicationJobTitle.Text = result.ToString();
                            LabelApplicationJobID.Text = jobId.ToString();
                        }
                        else
                        {
                            // DEBUG: Job not found
                            LabelMessage.Text = $"Job with ID {jobId} not found.";
                            LabelMessage.CssClass = "alert alert-warning";
                            LabelMessage.Visible = true;
                            return;
                        }
                    }
                }

                // Get applications for this job
                DataTable applicationsData = GetJobApplicationsFromDatabase(jobId);

                // DEBUG: Check if we have data
                if (applicationsData.Rows.Count == 0)
                {
                    LabelMessage.Text = $"No applications found for Job ID: {jobId}";
                    LabelMessage.CssClass = "alert alert-info";
                    LabelMessage.Visible = true;
                }
                else
                {
                    LabelMessage.Text = $"Found {applicationsData.Rows.Count} applications for Job ID: {jobId}";
                    LabelMessage.CssClass = "alert alert-success";
                    LabelMessage.Visible = true;
                }

                RepeaterApplications.DataSource = applicationsData;
                RepeaterApplications.DataBind();

                // Set applications count
                LabelApplicationsCount.Text = applicationsData.Rows.Count.ToString();

                // Show the applications modal
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowApplicationsModal",
                    "var modal = new bootstrap.Modal(document.getElementById('viewApplicationsModal')); modal.show();", true);
            }
            catch (Exception ex)
            {
                LabelMessage.Text = $"Error loading job applications: {ex.Message}";
                LabelMessage.CssClass = "alert alert-danger";
                LabelMessage.Visible = true;

                // Additional debugging
                System.Diagnostics.Debug.WriteLine($"LoadJobApplications Error: {ex.ToString()}");
            }
        }

        // UPDATED METHOD: Get Job Applications from Database with better error handling
        private DataTable GetJobApplicationsFromDatabase(int jobId)
        {
            DataTable dt = new DataTable();

            // Updated query to match your table structure exactly
            string query = @"
        SELECT 
            ja.ApplicationID,
            ja.JobID,
            ja.PhotographerID,
            ja.ClientID,
            ja.ApplicationDate,
            ja.Status,
            ja.Message,
            ja.IsRead,
            COALESCE(u.FullName, 'Unknown Photographer') as PhotographerName,
            COALESCE(u.Email, 'No Email') as PhotographerEmail
        FROM JobApplications ja
        LEFT JOIN Users u ON ja.PhotographerID = u.UserID
        WHERE ja.JobID = @JobID
        ORDER BY ja.ApplicationDate DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        conn.Open();

                        // DEBUG: Log the query being executed
                        System.Diagnostics.Debug.WriteLine($"Executing query for JobID: {jobId}");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);

                        // DEBUG: Log results
                        System.Diagnostics.Debug.WriteLine($"Query returned {dt.Rows.Count} rows");

                        // DEBUG: Print first few rows if any exist
                        if (dt.Rows.Count > 0)
                        {
                            for (int i = 0; i < Math.Min(3, dt.Rows.Count); i++)
                            {
                                var row = dt.Rows[i];
                                System.Diagnostics.Debug.WriteLine($"Row {i}: ApplicationID={row["ApplicationID"]}, PhotographerName={row["PhotographerName"]}, Status={row["Status"]}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetJobApplicationsFromDatabase Error: {ex.ToString()}");
                throw; // Re-throw to be caught by calling method
            }

            return dt;
        }

    

        protected void ButtonEditFromView_Click(object sender, EventArgs e)
        {
            // Get the job ID from ViewState
            if (ViewState["CurrentViewJobID"] != null)
            {
                int jobId = Convert.ToInt32(ViewState["CurrentViewJobID"]);

                // Hide view modal and show edit modal
                ScriptManager.RegisterStartupScript(this, GetType(), "SwitchModals",
                    @"var viewModal = bootstrap.Modal.getInstance(document.getElementById('viewJobModal')); 
                      if(viewModal) viewModal.hide(); 
                      setTimeout(function() { 
                          var editModal = new bootstrap.Modal(document.getElementById('editJobModal')); 
                          editModal.show(); 
                      }, 300);", true);

                // Load job for editing
                LoadJobForEdit(jobId);
            }
        }

        private void LoadJobForEdit(int jobId)
        {
            try
            {
                string query = @"
                    SELECT JobID, JobTitle, JobDescription, Location, Budget, PostedBy 
                    FROM Jobs 
                    WHERE JobID = @JobID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                HiddenJobID.Value = reader["JobID"].ToString();
                                TextBoxEditTitle.Text = reader["JobTitle"].ToString();
                                TextBoxEditDescription.Text = reader["JobDescription"].ToString();
                                TextBoxEditLocation.Text = reader["Location"].ToString();
                                TextBoxEditBudget.Text = reader["Budget"].ToString();
                                TextBoxEditPostedBy.Text = reader["PostedBy"].ToString();

                                // Show the modal using JavaScript
                                ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal",
                                    "var modal = new bootstrap.Modal(document.getElementById('editJobModal')); modal.show();", true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LabelMessage.Text = "Error loading job details for editing.";
                LabelMessage.CssClass = "alert alert-danger";
                LabelMessage.Visible = true;
            }
        }

        protected void ButtonSaveChanges_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    int jobId = Convert.ToInt32(HiddenJobID.Value);

                    string updateQuery = @"
                        UPDATE Jobs 
                        SET JobTitle = @JobTitle, 
                            JobDescription = @JobDescription, 
                            Location = @Location, 
                            Budget = @Budget, 
                            PostedBy = @PostedBy 
                        WHERE JobID = @JobID";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@JobID", jobId);
                            cmd.Parameters.AddWithValue("@JobTitle", TextBoxEditTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@JobDescription", TextBoxEditDescription.Text.Trim());
                            cmd.Parameters.AddWithValue("@Location", TextBoxEditLocation.Text.Trim());
                            cmd.Parameters.AddWithValue("@Budget", Convert.ToDecimal(TextBoxEditBudget.Text));
                            cmd.Parameters.AddWithValue("@PostedBy", TextBoxEditPostedBy.Text.Trim());

                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                // Success message
                                LabelMessage.Text = "Job updated successfully!";
                                LabelMessage.CssClass = "alert alert-success";
                                LabelMessage.Visible = true;

                                // Reload the jobs to show updated data
                                LoadJobs();

                                // Hide modal and clear form
                                ScriptManager.RegisterStartupScript(this, GetType(), "HideModal",
                                    "var modal = bootstrap.Modal.getInstance(document.getElementById('editJobModal')); if(modal) modal.hide();", true);
                                ClearEditForm();
                            }
                            else
                            {
                                LabelMessage.Text = "Failed to update job. Please try again.";
                                LabelMessage.CssClass = "alert alert-warning";
                                LabelMessage.Visible = true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LabelMessage.Text = "Error updating job. Please check your input and try again.";
                    LabelMessage.CssClass = "alert alert-danger";
                    LabelMessage.Visible = true;
                }
            }
        }

        protected void ButtonDeleteJob_Click(object sender, EventArgs e)
        {
            try
            {
                int jobId = Convert.ToInt32(HiddenJobID.Value);

                string deleteQuery = "DELETE FROM Jobs WHERE JobID = @JobID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Success message
                            LabelMessage.Text = "Job deleted successfully!";
                            LabelMessage.CssClass = "alert alert-success";
                            LabelMessage.Visible = true;

                            // Reload the jobs
                            LoadJobs();

                            // Hide modal and clear form
                            ScriptManager.RegisterStartupScript(this, GetType(), "HideModal",
                                "var modal = bootstrap.Modal.getInstance(document.getElementById('editJobModal')); if(modal) modal.hide();", true);
                            ClearEditForm();
                        }
                        else
                        {
                            LabelMessage.Text = "Failed to delete job. Please try again.";
                            LabelMessage.CssClass = "alert alert-warning";
                            LabelMessage.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LabelMessage.Text = "Error deleting job. Please try again.";
                LabelMessage.CssClass = "alert alert-danger";
                LabelMessage.Visible = true;
            }
        }

        private void ClearEditForm()
        {
            HiddenJobID.Value = "";
            TextBoxEditTitle.Text = "";
            TextBoxEditDescription.Text = "";
            TextBoxEditLocation.Text = "";
            TextBoxEditBudget.Text = "";
            TextBoxEditPostedBy.Text = "";
        }

        private void ClearViewForm()
        {
            LabelViewJobID.Text = "";
            LabelViewTitle.Text = "";
            LabelViewDescription.Text = "";
            LabelViewLocation.Text = "";
            LabelViewBudget.Text = "";
            LabelViewPostedBy.Text = "";
            LabelViewCompany.Text = "";
            LabelViewDatePosted.Text = "";
            ViewState["CurrentViewJobID"] = null;
        }
    }
}