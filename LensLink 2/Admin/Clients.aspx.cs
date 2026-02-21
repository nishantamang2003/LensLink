using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO;
using System.Security.Cryptography;

namespace LensLink_2.Admin
{
    public partial class Clients : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStatistics();
                LoadStatesDropdown();
                BindClientsGrid();
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Clients
                    string totalQuery = "SELECT COUNT(*) FROM ClientProfiles";
                    using (SqlCommand cmd = new SqlCommand(totalQuery, conn))
                    {
                        lblTotalClients.Text = cmd.ExecuteScalar().ToString();
                    }

                    // Company Clients (clients with company name)
                    string companyQuery = "SELECT COUNT(*) FROM ClientProfiles WHERE CompanyName IS NOT NULL AND CompanyName != ''";
                    using (SqlCommand cmd = new SqlCommand(companyQuery, conn))
                    {
                        lblCompanyClients.Text = cmd.ExecuteScalar().ToString();
                    }

                    // Individual Clients (clients without company name)
                    string individualQuery = "SELECT COUNT(*) FROM ClientProfiles WHERE CompanyName IS NULL OR CompanyName = ''";
                    using (SqlCommand cmd = new SqlCommand(individualQuery, conn))
                    {
                        lblIndividualClients.Text = cmd.ExecuteScalar().ToString();
                    }

                    // New This Month (proper date-based calculation)
                    string newThisMonthQuery = @"
                        SELECT COUNT(*) FROM Users 
                        WHERE UserType = 'Client' 
                        AND CreatedAt >= DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0)
                        AND CreatedAt < DATEADD(month, DATEDIFF(month, 0, GETDATE()) + 1, 0)";

                    using (SqlCommand cmd = new SqlCommand(newThisMonthQuery, conn))
                    {
                        lblNewThisMonth.Text = cmd.ExecuteScalar().ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading statistics: " + ex.Message, "error");
            }
        }

        private void LoadStatesDropdown()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT DISTINCT State FROM ClientProfiles WHERE State IS NOT NULL AND State != '' ORDER BY State";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            ddlState.Items.Clear();
                            ddlState.Items.Add(new ListItem("All States", ""));

                            while (reader.Read())
                            {
                                ddlState.Items.Add(new ListItem(reader["State"].ToString(), reader["State"].ToString()));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Don't show error for states dropdown as it's not critical
                System.Diagnostics.Debug.WriteLine("Error loading states: " + ex.Message);
            }
        }

        private void BindClientsGrid()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = BuildClientsQuery();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        AddFilterParameters(cmd);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            gvClients.DataSource = dt;
                            gvClients.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading clients: " + ex.Message, "error");
            }
        }

        private string BuildClientsQuery()
        {
            StringBuilder query = new StringBuilder();
            query.Append(@"
                SELECT 
                    cp.ClientID,
                    cp.UserID,
                    ISNULL(cp.FirstName, '') as FirstName,
                    ISNULL(cp.LastName, '') as LastName,
                    ISNULL(cp.CompanyName, '') as CompanyName,
                    ISNULL(cp.Address, '') as Address,
                    ISNULL(cp.City, '') as City,
                    ISNULL(cp.State, '') as State,
                    ISNULL(cp.ZipCode, '') as ZipCode,
                    ISNULL(cp.Bio, '') as Bio,
                    ISNULL(cp.Email, '') as Email,
                    ISNULL(u.PhoneNumber, '') as PhoneNumber,
                    u.CreatedAt
                FROM ClientProfiles cp
                INNER JOIN Users u ON cp.UserID = u.UserID
                WHERE 1=1
            ");

            // Add search filter
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query.Append(" AND (cp.FirstName LIKE @Search OR cp.LastName LIKE @Search OR cp.CompanyName LIKE @Search OR cp.Email LIKE @Search)");
            }

            // Add client type filter
            if (!string.IsNullOrEmpty(ddlClientType.SelectedValue))
            {
                if (ddlClientType.SelectedValue == "Company")
                {
                    query.Append(" AND cp.CompanyName IS NOT NULL AND cp.CompanyName != ''");
                }
                else if (ddlClientType.SelectedValue == "Individual")
                {
                    query.Append(" AND (cp.CompanyName IS NULL OR cp.CompanyName = '')");
                }
            }

            // Add state filter
            if (!string.IsNullOrEmpty(ddlState.SelectedValue))
            {
                query.Append(" AND cp.State = @State");
            }

            // Add sorting
            string sortExpression = ViewState["SortExpression"] as string ?? ddlSortBy.SelectedValue;
            string sortDirection = ViewState["SortDirection"] as string ?? "ASC";

            if (!string.IsNullOrEmpty(sortExpression))
            {
                if (sortExpression == "CreatedAt")
                {
                    query.Append(" ORDER BY u.CreatedAt DESC");
                }
                else
                {
                    query.Append($" ORDER BY cp.{sortExpression} {sortDirection}");
                }
            }
            else
            {
                query.Append(" ORDER BY cp.FirstName ASC, cp.LastName ASC");
            }

            return query.ToString();
        }

        private void AddFilterParameters(SqlCommand cmd)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");
            }

            if (!string.IsNullOrEmpty(ddlState.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@State", ddlState.SelectedValue);
            }
        }

        protected void btnAddClient_Click(object sender, EventArgs e)
        {
            ShowClientForm(0); // 0 for new client
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindClientsGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlClientType.SelectedIndex = 0;
            ddlState.SelectedIndex = 0;
            ddlSortBy.SelectedValue = "FirstName";
            pnlClientForm.Visible = false;
            BindClientsGrid();
        }

        protected void btnCancelForm_Click(object sender, EventArgs e)
        {
            pnlClientForm.Visible = false;
            ClearForm();
        }

        protected void btnSaveClient_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    int clientId = 0;
                    int.TryParse(hfClientID.Value, out clientId);

                    if (clientId == 0)
                    {
                        InsertClient();
                    }
                    else
                    {
                        UpdateClient(clientId);
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error saving client: " + ex.Message, "error");
                }
            }
        }

        private void InsertClient()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // First create a user account
                    string userQuery = @"
                        INSERT INTO Users (Email, PasswordHash, FirstName, LastName, PhoneNumber, UserType, IsActive, IsEmailVerified, CreatedAt, UpdatedAt)
                        VALUES (@Email, @PasswordHash, @FirstName, @LastName, @PhoneNumber, 'Client', 1, 0, GETDATE(), GETDATE());
                        SELECT CAST(SCOPE_IDENTITY() as int)";

                    int newUserId = 0;

                    using (SqlCommand cmd = new SqlCommand(userQuery, conn, transaction))
                    {
                        // Use a simple hash for the password
                        string tempPassword = "TempPassword123!";
                        string passwordHash = ComputeSha256Hash(tempPassword);

                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrEmpty(txtPhoneNumber.Text.Trim()) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());

                        newUserId = (int)cmd.ExecuteScalar();
                    }

                    // Then create the client profile
                    if (newUserId > 0)
                    {
                        string clientQuery = @"
                            INSERT INTO ClientProfiles (UserID, FirstName, LastName, CompanyName, Address, City, State, ZipCode, Bio, Email)
                            VALUES (@UserID, @FirstName, @LastName, @CompanyName, @Address, @City, @State, @ZipCode, @Bio, @Email);
                            SELECT CAST(SCOPE_IDENTITY() as int)";

                        using (SqlCommand cmd = new SqlCommand(clientQuery, conn, transaction))
                        {
                            AddClientParameters(cmd);
                            cmd.Parameters.AddWithValue("@UserID", newUserId);

                            int newClientId = (int)cmd.ExecuteScalar();
                            if (newClientId > 0)
                            {
                                transaction.Commit();
                                ShowMessage("Client added successfully! Temporary password: TempPassword123!", "success");
                                pnlClientForm.Visible = false;
                                ClearForm();
                                LoadStatistics();
                                BindClientsGrid();
                            }
                            else
                            {
                                transaction.Rollback();
                                ShowMessage("Error adding client profile.", "error");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ShowMessage("Error adding client: " + ex.Message, "error");
                }
            }
        }

        private void UpdateClient(int clientId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // First get the UserID for this client
                    string getUserIdQuery = "SELECT UserID FROM ClientProfiles WHERE ClientID = @ClientID";
                    int userId = 0;

                    using (SqlCommand cmd = new SqlCommand(getUserIdQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        object result = cmd.ExecuteScalar();
                        if (result != null) userId = (int)result;
                    }

                    if (userId > 0)
                    {
                        // Update the user record
                        string userQuery = @"
                            UPDATE Users 
                            SET Email = @Email, 
                                FirstName = @FirstName,
                                LastName = @LastName,
                                PhoneNumber = @PhoneNumber,
                                UpdatedAt = GETDATE()
                            WHERE UserID = @UserID";

                        using (SqlCommand cmd = new SqlCommand(userQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                            cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrEmpty(txtPhoneNumber.Text.Trim()) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Update the client profile
                    string clientQuery = @"
                        UPDATE ClientProfiles 
                        SET FirstName = @FirstName,
                            LastName = @LastName,
                            CompanyName = @CompanyName,
                            Address = @Address,
                            City = @City,
                            State = @State,
                            ZipCode = @ZipCode,
                            Bio = @Bio,
                            Email = @Email
                        WHERE ClientID = @ClientID";

                    using (SqlCommand cmd = new SqlCommand(clientQuery, conn, transaction))
                    {
                        AddClientParameters(cmd);
                        cmd.Parameters.AddWithValue("@ClientID", clientId);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            transaction.Commit();
                            ShowMessage("Client updated successfully!", "success");
                            pnlClientForm.Visible = false;
                            ClearForm();
                            LoadStatistics();
                            BindClientsGrid();
                        }
                        else
                        {
                            transaction.Rollback();
                            ShowMessage("Error updating client.", "error");
                        }
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ShowMessage("Error updating client: " + ex.Message, "error");
                }
            }
        }

        private void AddClientParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
            cmd.Parameters.AddWithValue("@CompanyName", string.IsNullOrEmpty(txtCompanyName.Text.Trim()) ? (object)DBNull.Value : txtCompanyName.Text.Trim());
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(txtAddress.Text.Trim()) ? (object)DBNull.Value : txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@City", string.IsNullOrEmpty(txtCity.Text.Trim()) ? (object)DBNull.Value : txtCity.Text.Trim());
            cmd.Parameters.AddWithValue("@State", string.IsNullOrEmpty(txtState.Text.Trim()) ? (object)DBNull.Value : txtState.Text.Trim());
            cmd.Parameters.AddWithValue("@ZipCode", string.IsNullOrEmpty(txtZipCode.Text.Trim()) ? (object)DBNull.Value : txtZipCode.Text.Trim());
            cmd.Parameters.AddWithValue("@Bio", string.IsNullOrEmpty(txtBio.Text.Trim()) ? (object)DBNull.Value : txtBio.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
        }

        private void ClearForm()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtCompanyName.Text = "";
            txtAddress.Text = "";
            txtCity.Text = "";
            txtState.Text = "";
            txtZipCode.Text = "";
            txtBio.Text = "";
            txtEmail.Text = "";
            txtPhoneNumber.Text = "";
            hfClientID.Value = "";
            hfUserID.Value = "";
            lblFormTitle.Text = "Add New Client";
        }

        protected void gvClients_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvClients.PageIndex = e.NewPageIndex;
            BindClientsGrid();
        }

        protected void gvClients_Sorting(object sender, GridViewSortEventArgs e)
        {
            string sortExpression = e.SortExpression;
            string sortDirection = "ASC";

            if (ViewState["SortExpression"] != null && ViewState["SortExpression"].ToString() == sortExpression)
            {
                if (ViewState["SortDirection"] != null && ViewState["SortDirection"].ToString() == "ASC")
                {
                    sortDirection = "DESC";
                }
            }

            ViewState["SortExpression"] = sortExpression;
            ViewState["SortDirection"] = sortDirection;

            BindClientsGrid();
        }

        protected void gvClients_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int clientId = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "ViewClient":
                    ViewClient(clientId);
                    break;

                case "EditClient":
                    EditClient(clientId);
                    break;

                case "DeleteClient":
                    DeleteClient(clientId);
                    break;
            }
        }

        protected void gvClients_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Add any additional formatting if needed
                DataRowView drv = (DataRowView)e.Row.DataItem;

                // Highlight company clients differently
                if (!string.IsNullOrEmpty(drv["CompanyName"].ToString()))
                {
                    e.Row.Style.Add("border-left", "3px solid #17a2b8");
                }
            }
        }

        private void ViewClient(int clientId)
        {
            // For now, just edit - you could create a separate view mode
            EditClient(clientId);
        }

        private void EditClient(int clientId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT cp.*, u.PhoneNumber 
                        FROM ClientProfiles cp
                        INNER JOIN Users u ON cp.UserID = u.UserID
                        WHERE cp.ClientID = @ClientID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate form with client data
                                hfClientID.Value = clientId.ToString();
                                hfUserID.Value = reader["UserID"].ToString();
                                txtFirstName.Text = reader["FirstName"].ToString();
                                txtLastName.Text = reader["LastName"].ToString();
                                txtCompanyName.Text = reader["CompanyName"].ToString();
                                txtAddress.Text = reader["Address"].ToString();
                                txtCity.Text = reader["City"].ToString();
                                txtState.Text = reader["State"].ToString();
                                txtZipCode.Text = reader["ZipCode"].ToString();
                                txtBio.Text = reader["Bio"].ToString();
                                txtEmail.Text = reader["Email"].ToString();
                                txtPhoneNumber.Text = reader["PhoneNumber"].ToString();

                                lblFormTitle.Text = "Edit Client - " + GetFullName(reader["FirstName"], reader["LastName"]);

                                ShowClientForm(clientId);
                            }
                            else
                            {
                                ShowMessage("Client not found.", "error");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading client details: " + ex.Message, "error");
            }
        }

        private void DeleteClient(int clientId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // First get the UserID for this client
                    string getUserIdQuery = "SELECT UserID FROM ClientProfiles WHERE ClientID = @ClientID";
                    int userId = 0;

                    using (SqlCommand cmd = new SqlCommand(getUserIdQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null) userId = (int)result;
                    }

                    if (userId > 0)
                    {
                        // Delete the user (will cascade to client profile due to foreign key constraint)
                        string query = "DELETE FROM Users WHERE UserID = @UserID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);

                            int result = cmd.ExecuteNonQuery();
                            if (result > 0)
                            {
                                ShowMessage("Client deleted successfully!", "success");
                                LoadStatistics();
                                BindClientsGrid();

                                // Hide form if editing this client
                                if (hfClientID.Value == clientId.ToString())
                                {
                                    pnlClientForm.Visible = false;
                                    ClearForm();
                                }
                            }
                            else
                            {
                                ShowMessage("Error: Client not found or could not be deleted.", "error");
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // Foreign key constraint error
                {
                    ShowMessage("Cannot delete client: This client is referenced by other records in the system.", "error");
                }
                else
                {
                    ShowMessage("Error deleting client: " + ex.Message, "error");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting client: " + ex.Message, "error");
            }
        }

        private void ShowClientForm(int clientId)
        {
            pnlClientForm.Visible = true;

            // Scroll to form
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollToForm",
                "document.getElementById('" + pnlClientForm.ClientID + "').scrollIntoView({behavior: 'smooth'});", true);
        }

        private void ShowMessage(string message, string type)
        {
            string alertClass = type == "success" ? "alert-success" : "alert-danger";
            string iconClass = type == "success" ? "fas fa-check-circle" : "fas fa-exclamation-triangle";

            string script = $@"
                var alertDiv = document.createElement('div');
                alertDiv.className = 'alert {alertClass} alert-dismissible fade show mt-3';
                alertDiv.innerHTML = `
                    <i class='{iconClass}'></i> {message}
                    <button type='button' class='btn-close' onclick='this.parentElement.remove()'>&times;</button>
                `;
                alertDiv.style.position = 'fixed';
                alertDiv.style.top = '20px';
                alertDiv.style.right = '20px';
                alertDiv.style.zIndex = '9999';
                alertDiv.style.minWidth = '300px';
                document.body.appendChild(alertDiv);
                
                setTimeout(function() {{
                    if (alertDiv.parentNode) {{
                        alertDiv.parentNode.removeChild(alertDiv);
                    }}
                }}, 5000);
            ";

            ScriptManager.RegisterStartupScript(this, GetType(), "showMessage", script, true);
        }

        // Helper methods for GridView display
        protected string GetFullName(object firstName, object lastName)
        {
            string first = firstName?.ToString() ?? "";
            string last = lastName?.ToString() ?? "";
            return (first + " " + last).Trim();
        }

        protected string GetFormattedAddress(object address, object city, object state, object zipCode)
        {
            List<string> addressParts = new List<string>();

            if (address != null && !string.IsNullOrEmpty(address.ToString()))
                addressParts.Add(address.ToString());

            List<string> cityStateZip = new List<string>();
            if (city != null && !string.IsNullOrEmpty(city.ToString()))
                cityStateZip.Add(city.ToString());
            if (state != null && !string.IsNullOrEmpty(state.ToString()))
                cityStateZip.Add(state.ToString());
            if (zipCode != null && !string.IsNullOrEmpty(zipCode.ToString()))
                cityStateZip.Add(zipCode.ToString());

            if (cityStateZip.Count > 0)
                addressParts.Add(string.Join(", ", cityStateZip));

            if (addressParts.Count == 0)
                return "<em class='text-muted'>No address provided</em>";

            return string.Join("<br>", addressParts);
        }

        protected string GetBioPreview(object bio)
        {
            if (bio == null || string.IsNullOrEmpty(bio.ToString()))
                return "<em class='text-muted'>No bio provided</em>";

            string bioText = bio.ToString();
            if (bioText.Length > 100)
                return bioText.Substring(0, 100) + "...";

            return bioText;
        }

        protected string GetClientType(object companyName)
        {
            if (companyName != null && !string.IsNullOrEmpty(companyName.ToString()))
                return "Company";
            else
                return "Individual";
        }

        protected string GetClientTypeClass(object companyName)
        {
            if (companyName != null && !string.IsNullOrEmpty(companyName.ToString()))
                return "badge badge-info";
            else
                return "badge badge-secondary";
        }

        // Additional utility methods
        protected string FormatPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length < 10)
                return phoneNumber;

            // Format as (XXX) XXX-XXXX
            string cleaned = new string(phoneNumber.Where(char.IsDigit).ToArray());
            if (cleaned.Length == 10)
                return $"({cleaned.Substring(0, 3)}) {cleaned.Substring(3, 3)}-{cleaned.Substring(6, 4)}";

            return phoneNumber;
        }

        protected string GetInitials(object firstName, object lastName)
        {
            string first = firstName?.ToString() ?? "";
            string last = lastName?.ToString() ?? "";

            string initials = "";
            if (!string.IsNullOrEmpty(first))
                initials += first[0];
            if (!string.IsNullOrEmpty(last))
                initials += last[0];

            return initials.ToUpper();
        }

        // Method to export clients data
        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetClientsForExport();
                ExportToCSV(dt, "ClientsReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting data: " + ex.Message, "error");
            }
        }

        private DataTable GetClientsForExport()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = BuildClientsQuery();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddFilterParameters(cmd);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        private void ExportToCSV(DataTable dt, string fileName)
        {
            StringBuilder sb = new StringBuilder();

            // Add headers
            string[] headers = { "Client ID", "First Name", "Last Name", "Company Name",
                               "Email", "Phone", "Address", "City", "State", "Zip Code", "Bio", "Created Date" };
            sb.AppendLine(string.Join(",", headers.Select(h => "\"" + h + "\"")));

            // Add data rows
            foreach (DataRow row in dt.Rows)
            {
                List<string> values = new List<string>();
                values.Add("\"" + row["ClientID"].ToString() + "\"");
                values.Add("\"" + row["FirstName"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["LastName"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["CompanyName"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["Email"].ToString() + "\"");
                values.Add("\"" + row["PhoneNumber"].ToString() + "\"");
                values.Add("\"" + row["Address"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["City"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["State"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["ZipCode"].ToString() + "\"");
                values.Add("\"" + row["Bio"].ToString().Replace("\"", "\"\"").Replace("\n", " ").Replace("\r", " ") + "\"");
                values.Add("\"" + Convert.ToDateTime(row["CreatedAt"]).ToString("yyyy-MM-dd") + "\"");

                sb.AppendLine(string.Join(",", values));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.Write(sb.ToString());
            Response.End();
        }

        // SHA256 Hash function for passwords
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}