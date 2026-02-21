using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Web;

namespace LensLink_2.Admin
{
    public partial class Photographers : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        // Add a property to track current view state
        private string CurrentViewState
        {
            get { return ViewState["CurrentViewState"] as string ?? "All"; }
            set { ViewState["CurrentViewState"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    LoadAllPhotographers();
                    SetActiveTab("All");
                    CurrentViewState = "All";
                }
            }
            catch (Exception ex)
            {
                LogError("Page_Load", ex);
                ShowMessage("Error loading page: " + ex.Message, "error");
            }
        }

        #region Filter Tab Events

        protected void btnAllPhotographers_Click(object sender, EventArgs e)
        {
            try
            {
                LoadAllPhotographers();
                SetActiveTab("All");
                HidePanels();
                pnlMainGrid.Visible = true;
                CurrentViewState = "All";
            }
            catch (Exception ex)
            {
                LogError("btnAllPhotographers_Click", ex);
                ShowMessage("Error loading all photographers", "error");
            }
        }

        protected void btnPendingVerification_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPendingVerifications();
                SetActiveTab("Pending");
                HidePanels();
                pnlPendingVerifications.Visible = true;
                CurrentViewState = "Pending";
            }
            catch (Exception ex)
            {
                LogError("btnPendingVerification_Click", ex);
                ShowMessage("Error loading pending verifications", "error");
            }
        }

        protected void btnVerified_Click(object sender, EventArgs e)
        {
            try
            {
                LoadVerifiedPhotographers();
                SetActiveTab("Verified");
                HidePanels();
                pnlVerifiedPhotographers.Visible = true;
                CurrentViewState = "Verified";
            }
            catch (Exception ex)
            {
                LogError("btnVerified_Click", ex);
                ShowMessage("Error loading verified photographers", "error");
            }
        }

        protected void btnRejected_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPhotographersByStatus("Rejected");
                SetActiveTab("Rejected");
                HidePanels();
                pnlMainGrid.Visible = true;
                CurrentViewState = "Rejected";
            }
            catch (Exception ex)
            {
                LogError("btnRejected_Click", ex);
                ShowMessage("Error loading rejected photographers", "error");
            }
        }

        protected void btnUnverified_Click(object sender, EventArgs e)
        {
            try
            {
                LoadUnverifiedPhotographers();
                SetActiveTab("Unverified");
                HidePanels();
                pnlMainGrid.Visible = true;
                CurrentViewState = "Unverified";
            }
            catch (Exception ex)
            {
                LogError("btnUnverified_Click", ex);
                ShowMessage("Error loading unverified photographers", "error");
            }
        }

        #endregion

        #region Data Loading Methods

        private void LoadAllPhotographers()
        {
            string query = @"
            SELECT DISTINCT
                pp.PhotographerID,
                pp.FirstName + ' ' + pp.LastName AS FullName,
                u.Email,
                ISNULL(u.PhoneNumber, '') AS PhoneNumber,
                ISNULL(pp.BusinessName, '') AS BusinessName,
                ISNULL(pp.AvailabilityStatus, 'Available') AS AvailabilityStatus,
                pp.IsVerified,
                vr.RequestID,
                ISNULL(vr.Status, '') AS RequestStatus,
                vr.RequestDate
            FROM PhotographerProfiles pp
            INNER JOIN Users u ON pp.UserID = u.UserID
            LEFT JOIN VerificationRequests vr ON pp.PhotographerID = vr.PhotographerID
                AND vr.RequestID = (
                    SELECT TOP 1 RequestID 
                    FROM VerificationRequests 
                    WHERE PhotographerID = pp.PhotographerID 
                    ORDER BY RequestDate DESC
                )
            ORDER BY pp.PhotographerID DESC";

            BindGridView(GridViewPhotographers, query);
        }

        private void LoadPendingVerifications()
        {
            string query = @"
            SELECT 
                vr.RequestID,
                vr.PhotographerID,
                pp.FirstName + ' ' + pp.LastName AS PhotographerName,
                ISNULL(pp.BusinessName, '') AS BusinessName,
                vr.RequestDate,
                ISNULL(vr.PortfolioURL, '') AS PortfolioURL,
                ISNULL(vr.DocumentPath, '') AS DocumentPath,
                pp.IsVerified,
                vr.Status AS RequestStatus
            FROM VerificationRequests vr
            INNER JOIN PhotographerProfiles pp ON vr.PhotographerID = pp.PhotographerID
            WHERE vr.Status = 'Pending'
            ORDER BY vr.RequestDate ASC";

            BindGridView(gvPendingVerifications, query);
        }

        private void LoadVerifiedPhotographers()
        {
            string query = @"
            SELECT 
                pp.PhotographerID,
                pp.FirstName + ' ' + pp.LastName AS PhotographerName,
                ISNULL(pp.BusinessName, '') AS BusinessName,
                pp.VerificationDate,
                ISNULL(pp.PortfolioURL, '') AS PortfolioURL
            FROM PhotographerProfiles pp
            WHERE pp.IsVerified = 1
            ORDER BY pp.VerificationDate DESC";

            BindGridView(gvVerifiedPhotographers, query);
        }

        private void LoadPhotographersByStatus(string status)
        {
            string query = @"
            SELECT DISTINCT
                pp.PhotographerID,
                pp.FirstName + ' ' + pp.LastName AS FullName,
                u.Email,
                ISNULL(u.PhoneNumber, '') AS PhoneNumber,
                ISNULL(pp.BusinessName, '') AS BusinessName,
                ISNULL(pp.AvailabilityStatus, 'Available') AS AvailabilityStatus,
                pp.IsVerified,
                vr.RequestID,
                vr.Status AS RequestStatus,
                vr.RequestDate
            FROM PhotographerProfiles pp
            INNER JOIN Users u ON pp.UserID = u.UserID
            INNER JOIN VerificationRequests vr ON pp.PhotographerID = vr.PhotographerID
            WHERE vr.Status = @Status
                AND vr.RequestID = (
                    SELECT TOP 1 RequestID 
                    FROM VerificationRequests 
                    WHERE PhotographerID = pp.PhotographerID 
                    ORDER BY RequestDate DESC
                )
            ORDER BY vr.RequestDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        GridViewPhotographers.DataSource = dt;
                        GridViewPhotographers.DataBind();
                    }
                }
            }
        }

        private void LoadUnverifiedPhotographers()
        {
            string query = @"
            SELECT DISTINCT
                pp.PhotographerID,
                pp.FirstName + ' ' + pp.LastName AS FullName,
                u.Email,
                ISNULL(u.PhoneNumber, '') AS PhoneNumber,
                ISNULL(pp.BusinessName, '') AS BusinessName,
                ISNULL(pp.AvailabilityStatus, 'Available') AS AvailabilityStatus,
                pp.IsVerified,
                vr.RequestID,
                ISNULL(vr.Status, '') AS RequestStatus,
                vr.RequestDate
            FROM PhotographerProfiles pp
            INNER JOIN Users u ON pp.UserID = u.UserID
            LEFT JOIN VerificationRequests vr ON pp.PhotographerID = vr.PhotographerID
                AND vr.RequestID = (
                    SELECT TOP 1 RequestID 
                    FROM VerificationRequests 
                    WHERE PhotographerID = pp.PhotographerID 
                    ORDER BY RequestDate DESC
                )
            WHERE pp.IsVerified = 0 
                AND (vr.Status IS NULL OR vr.Status NOT IN ('Pending', 'Approved'))
            ORDER BY pp.PhotographerID DESC";

            BindGridView(GridViewPhotographers, query);
        }

        private void BindGridView(GridView gridView, string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gridView.DataSource = dt;
                            gridView.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("BindGridView", ex);
                throw;
            }
        }

        // NEW METHOD: Refresh current view based on the current state
        private void RefreshCurrentView()
        {
            try
            {
                switch (CurrentViewState)
                {
                    case "All":
                        LoadAllPhotographers();
                        SetActiveTab("All");
                        HidePanels();
                        pnlMainGrid.Visible = true;
                        break;

                    case "Pending":
                        LoadPendingVerifications();
                        SetActiveTab("Pending");
                        HidePanels();
                        pnlPendingVerifications.Visible = true;
                        break;

                    case "Verified":
                        LoadVerifiedPhotographers();
                        SetActiveTab("Verified");
                        HidePanels();
                        pnlVerifiedPhotographers.Visible = true;
                        break;

                    case "Rejected":
                        LoadPhotographersByStatus("Rejected");
                        SetActiveTab("Rejected");
                        HidePanels();
                        pnlMainGrid.Visible = true;
                        break;

                    case "Unverified":
                        LoadUnverifiedPhotographers();
                        SetActiveTab("Unverified");
                        HidePanels();
                        pnlMainGrid.Visible = true;
                        break;

                    default:
                        LoadAllPhotographers();
                        SetActiveTab("All");
                        HidePanels();
                        pnlMainGrid.Visible = true;
                        CurrentViewState = "All";
                        break;
                }
            }
            catch (Exception ex)
            {
                LogError("RefreshCurrentView", ex);
                throw;
            }
        }

        #endregion

        #region Search Functionality

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    LoadAllPhotographers();
                    return;
                }

                string query = @"
                SELECT DISTINCT
                    pp.PhotographerID,
                    pp.FirstName + ' ' + pp.LastName AS FullName,
                    u.Email,
                    ISNULL(u.PhoneNumber, '') AS PhoneNumber,
                    ISNULL(pp.BusinessName, '') AS BusinessName,
                    ISNULL(pp.AvailabilityStatus, 'Available') AS AvailabilityStatus,
                    pp.IsVerified,
                    vr.RequestID,
                    ISNULL(vr.Status, '') AS RequestStatus,
                    vr.RequestDate
                FROM PhotographerProfiles pp
                INNER JOIN Users u ON pp.UserID = u.UserID
                LEFT JOIN VerificationRequests vr ON pp.PhotographerID = vr.PhotographerID
                    AND vr.RequestID = (
                        SELECT TOP 1 RequestID 
                        FROM VerificationRequests 
                        WHERE PhotographerID = pp.PhotographerID 
                        ORDER BY RequestDate DESC
                    )
                WHERE (pp.FirstName + ' ' + pp.LastName LIKE @SearchTerm
                    OR u.Email LIKE @SearchTerm
                    OR pp.BusinessName LIKE @SearchTerm
                    OR u.PhoneNumber LIKE @SearchTerm)
                ORDER BY pp.PhotographerID DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            GridViewPhotographers.DataSource = dt;
                            GridViewPhotographers.DataBind();
                        }
                    }
                }

                HidePanels();
                pnlMainGrid.Visible = true;
                CurrentViewState = "Search"; // Track search state
            }
            catch (Exception ex)
            {
                LogError("btnSearch_Click", ex);
                ShowMessage("Error performing search", "error");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Text = "";
                LoadAllPhotographers();
                SetActiveTab("All");
                HidePanels();
                pnlMainGrid.Visible = true;
                CurrentViewState = "All";
            }
            catch (Exception ex)
            {
                LogError("btnClear_Click", ex);
                ShowMessage("Error clearing search", "error");
            }
        }

        #endregion

        #region Verification Actions

        protected void btnDetailedApprove_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                string[] args = btn.CommandArgument.Split(',');
                int requestID = Convert.ToInt32(args[0]);
                int photographerID = Convert.ToInt32(args[1]);

                ApproveVerificationRequest(requestID, photographerID);
            }
            catch (Exception ex)
            {
                LogError("btnDetailedApprove_Click", ex);
                ShowMessage("Error approving verification", "error");
            }
        }

        protected void btnDetailedReject_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                string[] args = btn.CommandArgument.Split(',');
                int requestID = Convert.ToInt32(args[0]);
                int photographerID = Convert.ToInt32(args[1]);

                ShowRejectionModal(requestID, photographerID);
            }
            catch (Exception ex)
            {
                LogError("btnDetailedReject_Click", ex);
                ShowMessage("Error showing rejection modal", "error");
            }
        }

        protected void btnHiddenVerify_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfRequestID.Value) || string.IsNullOrEmpty(hfPhotographerID.Value))
                {
                    ShowMessage("Invalid request data", "error");
                    return;
                }

                int requestID = Convert.ToInt32(hfRequestID.Value);
                int photographerID = Convert.ToInt32(hfPhotographerID.Value);

                ApproveVerificationRequest(requestID, photographerID);
            }
            catch (Exception ex)
            {
                LogError("btnHiddenVerify_Click", ex);
                ShowMessage("Error verifying photographer", "error");
            }
        }

        protected void btnHiddenReject_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfRequestID.Value) || string.IsNullOrEmpty(hfPhotographerID.Value))
                {
                    ShowMessage("Invalid request data", "error");
                    return;
                }

                int requestID = Convert.ToInt32(hfRequestID.Value);
                int photographerID = Convert.ToInt32(hfPhotographerID.Value);
                string reason = hfRejectionReason.Value;

                if (string.IsNullOrEmpty(reason))
                {
                    ShowMessage("Rejection reason is required", "error");
                    return;
                }

                RejectVerificationRequest(requestID, photographerID, reason);
            }
            catch (Exception ex)
            {
                LogError("btnHiddenReject_Click", ex);
                ShowMessage("Error rejecting verification", "error");
            }
        }

        private void ApproveVerificationRequest(int requestID, int photographerID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Get valid AdminID - this method now has better validation
                        int adminID = GetValidAdminID(conn, transaction);

                        string updateRequestQuery;
                        SqlCommand cmd;

                        if (adminID == 0)
                        {
                            // If no valid admin found, update without AdminID reference
                            updateRequestQuery = @"
                    UPDATE VerificationRequests 
                    SET Status = 'Approved',
                        AdminRemarks = 'Verification approved by system (no admin available)',
                        ReviewDate = GETDATE()
                    WHERE RequestID = @RequestID";

                            cmd = new SqlCommand(updateRequestQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                        }
                        else
                        {
                            // Update with valid AdminID
                            updateRequestQuery = @"
                    UPDATE VerificationRequests 
                    SET Status = 'Approved',
                        AdminRemarks = 'Verification approved by admin',
                        ReviewedByAdminID = @AdminID,
                        ReviewDate = GETDATE()
                    WHERE RequestID = @RequestID";

                            cmd = new SqlCommand(updateRequestQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@AdminID", adminID);
                        }

                        using (cmd)
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Update photographer profile to verified
                        string updatePhotographerQuery = @"
                UPDATE PhotographerProfiles 
                SET IsVerified = 1,
                    VerificationDate = GETDATE()
                WHERE PhotographerID = @PhotographerID";

                        using (SqlCommand photographerCmd = new SqlCommand(updatePhotographerQuery, conn, transaction))
                        {
                            photographerCmd.Parameters.AddWithValue("@PhotographerID", photographerID);
                            photographerCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        ShowMessage("Photographer verified successfully!", "success");

                        // IMPORTANT: Refresh current view immediately
                        RefreshCurrentView();

                        // Add client-side notification for immediate feedback
                        string script = @"
                            try {
                                // Add visual feedback
                                var buttons = document.querySelectorAll('[data-photographer-id=""' + " + photographerID + @" + '""][data-request-id=""' + " + requestID + @" + '""]');
                                buttons.forEach(function(btn) {
                                    btn.style.background = '#27ae60';
                                    btn.textContent = '✓ Verified';
                                    btn.disabled = true;
                                });
                                
                                // Show success notification
                                console.log('Photographer verified successfully!');
                            } catch(e) {
                                console.error('Client-side update error:', e);
                            }
                        ";
                        ClientScript.RegisterStartupScript(this.GetType(), "verifySuccess_" + DateTime.Now.Ticks, script, true);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        LogError("ApproveVerificationRequest", ex);
                        ShowMessage($"Error approving verification: {ex.Message}", "error");
                        throw;
                    }
                }
            }
        }

        private void RejectVerificationRequest(int requestID, int photographerID, string reason)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Get valid AdminID - this method now has better validation
                        int adminID = GetValidAdminID(conn, transaction);

                        string updateQuery;
                        SqlCommand cmd;

                        if (adminID == 0)
                        {
                            // If no valid admin found, update without AdminID reference
                            updateQuery = @"
                    UPDATE VerificationRequests 
                    SET Status = 'Rejected',
                        AdminRemarks = @Reason,
                        ReviewDate = GETDATE()
                    WHERE RequestID = @RequestID";

                            cmd = new SqlCommand(updateQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@Reason", reason);
                        }
                        else
                        {
                            // Update with valid AdminID
                            updateQuery = @"
                    UPDATE VerificationRequests 
                    SET Status = 'Rejected',
                        AdminRemarks = @Reason,
                        ReviewedByAdminID = @AdminID,
                        ReviewDate = GETDATE()
                    WHERE RequestID = @RequestID";

                            cmd = new SqlCommand(updateQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@Reason", reason);
                            cmd.Parameters.AddWithValue("@AdminID", adminID);
                        }

                        using (cmd)
                        {
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        ShowMessage("Verification request rejected successfully!", "success");
                        pnlRejectionModal.Visible = false;

                        // IMPORTANT: Refresh current view immediately
                        RefreshCurrentView();

                        // Add client-side notification for immediate feedback
                        string script = @"
                            try {
                                // Add visual feedback
                                var buttons = document.querySelectorAll('[data-photographer-id=""' + " + photographerID + @" + '""][data-request-id=""' + " + requestID + @" + '""]');
                                buttons.forEach(function(btn) {
                                    btn.style.background = '#e74c3c';
                                    btn.textContent = '✗ Rejected';
                                    btn.disabled = true;
                                });
                                
                                // Show success notification
                                console.log('Verification request rejected successfully!');
                            } catch(e) {
                                console.error('Client-side update error:', e);
                            }
                        ";
                        ClientScript.RegisterStartupScript(this.GetType(), "rejectSuccess_" + DateTime.Now.Ticks, script, true);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        LogError("RejectVerificationRequest", ex);
                        ShowMessage($"Error rejecting verification: {ex.Message}", "error");
                        throw;
                    }
                }
            }
        }

        private int GetValidAdminID(SqlConnection conn, SqlTransaction transaction)
        {
            try
            {
                // First try to get from session
                int sessionAdminID = GetCurrentAdminID();

                // Only proceed with validation if we have a session admin ID
                if (sessionAdminID > 0)
                {
                    // Verify this AdminID exists in the Admins table
                    string checkAdminQuery = "SELECT COUNT(*) FROM Admins WHERE AdminID = @AdminID AND IsActive = 1";
                    using (SqlCommand cmd = new SqlCommand(checkAdminQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@AdminID", sessionAdminID);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            return sessionAdminID;
                        }
                        else
                        {
                            LogError("GetValidAdminID", new Exception($"Session AdminID {sessionAdminID} not found or inactive in Admins table"));
                        }
                    }
                }
                else
                {
                    LogError("GetValidAdminID", new Exception("No session AdminID available"));
                }

                // If session AdminID doesn't exist or is invalid, try to find any valid admin
                string getFirstAdminQuery = "SELECT TOP 1 AdminID FROM Admins WHERE IsActive = 1 ORDER BY AdminID";
                using (SqlCommand cmd = new SqlCommand(getFirstAdminQuery, conn, transaction))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        int foundAdminID = Convert.ToInt32(result);
                        LogError("GetValidAdminID", new Exception($"Using fallback AdminID: {foundAdminID}"));
                        return foundAdminID;
                    }
                }

                // If no active admins exist, log this critical issue
                LogError("GetValidAdminID", new Exception("CRITICAL: No active AdminID found in Admins table"));
                return 0; // Return 0 to indicate no valid admin found
            }
            catch (Exception ex)
            {
                LogError("GetValidAdminID", ex);
                return 0;
            }
        }

        // Helper method to debug admin table contents
        private void DebugAdminTable(SqlConnection conn, SqlTransaction transaction)
        {
            try
            {
                string debugQuery = "SELECT AdminID, Username, IsActive FROM Admins";
                using (SqlCommand cmd = new SqlCommand(debugQuery, conn, transaction))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        System.Diagnostics.Debug.WriteLine("=== Admin Table Contents ===");
                        while (reader.Read())
                        {
                            System.Diagnostics.Debug.WriteLine($"AdminID: {reader["AdminID"]}, Username: {reader["Username"]}, IsActive: {reader["IsActive"]}");
                        }
                        System.Diagnostics.Debug.WriteLine("=== End Admin Table ===");
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("DebugAdminTable", ex);
            }
        }

        #endregion

        #region Modal Handling

        private void ShowRejectionModal(int requestID, int photographerID)
        {
            try
            {
                // Load verification details
                LoadVerificationDetailsForModal(requestID);

                // Set hidden field data
                hdnRejectionData.Value = requestID + "," + photographerID;

                // Show modal
                pnlRejectionModal.Visible = true;
            }
            catch (Exception ex)
            {
                LogError("ShowRejectionModal", ex);
                ShowMessage("Error loading rejection modal", "error");
            }
        }

        private void LoadVerificationDetailsForModal(int requestID)
        {
            string query = @"
            SELECT 
                pp.FirstName + ' ' + pp.LastName AS PhotographerName,
                ISNULL(pp.BusinessName, '') AS BusinessName,
                vr.RequestDate,
                ISNULL(vr.PortfolioURL, '') AS PortfolioURL,
                ISNULL(vr.DocumentPath, '') AS DocumentPath
            FROM VerificationRequests vr
            INNER JOIN PhotographerProfiles pp ON vr.PhotographerID = pp.PhotographerID
            WHERE vr.RequestID = @RequestID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestID);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblPhotographerName.Text = reader["PhotographerName"].ToString();
                            lblBusinessName.Text = reader["BusinessName"].ToString();
                            lblRequestDate.Text = Convert.ToDateTime(reader["RequestDate"]).ToString("MMM dd, yyyy");

                            string portfolioUrl = reader["PortfolioURL"].ToString();
                            if (!string.IsNullOrEmpty(portfolioUrl))
                            {
                                lnkModalPortfolio.NavigateUrl = portfolioUrl;
                                lnkModalPortfolio.Visible = true;
                            }
                            else
                            {
                                lnkModalPortfolio.Visible = false;
                            }

                            string documentPath = reader["DocumentPath"].ToString();
                            if (!string.IsNullOrEmpty(documentPath))
                            {
                                lnkModalDocument.NavigateUrl = "~/" + documentPath;
                                lnkModalDocument.Visible = true;
                            }
                            else
                            {
                                lnkModalDocument.Visible = false;
                            }
                        }
                    }
                }
            }
        }

        protected void btnConfirmReject_Click(object sender, EventArgs e)
        {
            try
            {
                string reason = txtRejectionReason.Text.Trim();
                if (string.IsNullOrEmpty(reason))
                {
                    ShowMessage("Please provide a reason for rejection.", "error");
                    return;
                }

                if (string.IsNullOrEmpty(hdnRejectionData.Value))
                {
                    ShowMessage("Invalid rejection data.", "error");
                    return;
                }

                string[] data = hdnRejectionData.Value.Split(',');
                if (data.Length != 2)
                {
                    ShowMessage("Invalid rejection data format.", "error");
                    return;
                }

                int requestID = Convert.ToInt32(data[0]);
                int photographerID = Convert.ToInt32(data[1]);

                RejectVerificationRequest(requestID, photographerID, reason);

                // Clear modal
                txtRejectionReason.Text = "";
                pnlRejectionModal.Visible = false;
            }
            catch (Exception ex)
            {
                LogError("btnConfirmReject_Click", ex);
                ShowMessage("Error confirming rejection", "error");
            }
        }

        protected void btnCancelReject_Click(object sender, EventArgs e)
        {
            pnlRejectionModal.Visible = false;
            txtRejectionReason.Text = "";
        }

        #endregion

        #region GridView Events

        protected void GridViewPhotographers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                // Handle row commands if needed
                LogInfo("GridView command: " + e.CommandName);
            }
            catch (Exception ex)
            {
                LogError("GridViewPhotographers_RowCommand", ex);
            }
        }

        protected void gvPendingVerifications_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                // Handle row data binding if needed
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    // Additional row processing can be added here
                }
            }
            catch (Exception ex)
            {
                LogError("gvPendingVerifications_RowDataBound", ex);
            }
        }

        #endregion

        #region Helper Methods

        private void SetActiveTab(string activeTab)
        {
            try
            {
                // Reset all tabs
                btnAllPhotographers.CssClass = "filter-tab";
                btnPendingVerification.CssClass = "filter-tab";
                btnVerified.CssClass = "filter-tab";
                btnRejected.CssClass = "filter-tab";
                btnUnverified.CssClass = "filter-tab";

                // Set active tab
                switch (activeTab)
                {
                    case "All":
                        btnAllPhotographers.CssClass = "filter-tab active";
                        break;
                    case "Pending":
                        btnPendingVerification.CssClass = "filter-tab active";
                        break;
                    case "Verified":
                        btnVerified.CssClass = "filter-tab active";
                        break;
                    case "Rejected":
                        btnRejected.CssClass = "filter-tab active";
                        break;
                    case "Unverified":
                        btnUnverified.CssClass = "filter-tab active";
                        break;
                }
            }
            catch (Exception ex)
            {
                LogError("SetActiveTab", ex);
            }
        }

        private void HidePanels()
        {
            pnlPendingVerifications.Visible = false;
            pnlVerifiedPhotographers.Visible = false;
            pnlMainGrid.Visible = false;
        }

        private void ShowMessage(string message, string type)
        {
            try
            {
                // Safe message display with proper escaping
                string safeMessage = HttpUtility.JavaScriptStringEncode(message);
                string alertType = type == "success" ? "success" : "error";

                // Enhanced message with better UX
                string script = string.Format(@"
                    try {{
                        console.log('ShowMessage: {0} - Type: {1}');
                        
                        // Create a more user-friendly notification
                        var messageDiv = document.createElement('div');
                        messageDiv.className = 'alert alert-' + ('{1}' === 'success' ? 'success' : 'danger');
                        messageDiv.style.cssText = 'position: fixed; top: 20px; right: 20px; z-index: 9999; padding: 15px; border-radius: 5px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); max-width: 400px;';
                        messageDiv.innerHTML = '<strong>' + ('{1}' === 'success' ? '✓ Success!' : '✗ Error!') + '</strong><br>' + '{0}';
                        
                        document.body.appendChild(messageDiv);
                        
                        // Auto-remove after 5 seconds
                        setTimeout(function() {{
                            if (messageDiv && messageDiv.parentNode) {{
                                messageDiv.parentNode.removeChild(messageDiv);
                            }}
                        }}, 5000);
                        
                        // Also show in console for debugging
                        if ('{1}' === 'success') {{
                            console.log('✓ ' + '{0}');
                        }} else {{
                            console.error('✗ ' + '{0}');
                        }}
                    }} catch(e) {{
                        console.error('Error in ShowMessage:', e);
                        // Fallback to alert
                        alert('{0}');
                    }}
                ", safeMessage, alertType);

                ClientScript.RegisterStartupScript(this.GetType(), "message" + DateTime.Now.Ticks, script, true);
            }
            catch (Exception ex)
            {
                LogError("ShowMessage", ex);
            }
        }

        private int GetCurrentAdminID()
        {
            try
            {
                // Implement logic to get current admin's ID from session or user identity
                if (Session["AdminID"] != null)
                {
                    return Convert.ToInt32(Session["AdminID"]);
                }
                if (Session["UserID"] != null)
                {
                    return Convert.ToInt32(Session["UserID"]);
                }

                LogInfo("No AdminID or UserID found in session, using default ID");
                return 1; // Default admin ID - should be changed in production
            }
            catch (Exception ex)
            {
                LogError("GetCurrentAdminID", ex);
                return 1; // Return default on error
            }
        }

        // Helper methods for frontend template rendering
        protected string GetVerificationStatusClass(object isVerified, object requestStatus)
        {
            try
            {
                bool verified = false;
                if (isVerified != null && isVerified != DBNull.Value)
                {
                    verified = Convert.ToBoolean(isVerified);
                }

                string status = "";
                if (requestStatus != null && requestStatus != DBNull.Value)
                {
                    status = requestStatus.ToString();
                }

                if (verified)
                    return "status-verified";
                else if (status == "Pending")
                    return "status-pending";
                else if (status == "Rejected")
                    return "status-rejected";
                else
                    return "status-unverified";
            }
            catch (Exception ex)
            {
                LogError("GetVerificationStatusClass", ex);
                return "status-unverified";
            }
        }

        protected string GetVerificationStatusText(object isVerified, object requestStatus)
        {
            try
            {
                bool verified = false;
                if (isVerified != null && isVerified != DBNull.Value)
                {
                    verified = Convert.ToBoolean(isVerified);
                }

                string status = "";
                if (requestStatus != null && requestStatus != DBNull.Value)
                {
                    status = requestStatus.ToString();
                }

                if (verified)
                    return "Verified";
                else if (status == "Pending")
                    return "Pending";
                else if (status == "Rejected")
                    return "Rejected";
                else
                    return "Unverified";
            }
            catch (Exception ex)
            {
                LogError("GetVerificationStatusText", ex);
                return "Unknown";
            }
        }

        protected string GetActionButtonsTemplate(object isVerified, object requestStatus, object photographerID, object requestID)
        {
            try
            {
                bool verified = false;
                if (isVerified != null && isVerified != DBNull.Value)
                {
                    verified = Convert.ToBoolean(isVerified);
                }

                string status = "";
                if (requestStatus != null && requestStatus != DBNull.Value)
                {
                    status = requestStatus.ToString();
                }

                // Safe conversion to integers, defaulting to 0 if null/invalid
                int photoID = 0;
                if (photographerID != null && photographerID != DBNull.Value)
                {
                    if (!int.TryParse(photographerID.ToString(), out photoID))
                    {
                        photoID = 0;
                    }
                }

                int reqID = 0;
                if (requestID != null && requestID != DBNull.Value)
                {
                    if (!int.TryParse(requestID.ToString(), out reqID))
                    {
                        reqID = 0;
                    }
                }

                if (verified)
                {
                    return "<span class='text-success'>Verified ✓</span>";
                }
                else if (status == "Pending" && photoID > 0 && reqID > 0)
                {
                    // Create safe JavaScript function calls with better UX
                    string verifyButtonId = "btnVerify_" + photoID + "_" + reqID;
                    string rejectButtonId = "btnReject_" + photoID + "_" + reqID;

                    return string.Format(@"
                        <div class='action-buttons' id='actionButtons_{1}_{2}'>
                            <button type='button' id='{0}' class='btn btn-success btn-sm' 
                                    data-photographer-id='{1}' data-request-id='{2}'
                                    onclick='verifyPhotographer({1}, {2})'
                                    onmouseover='this.style.transform=""scale(1.05)""'
                                    onmouseout='this.style.transform=""scale(1)""'>
                                ✓ Verify
                            </button>
                            <button type='button' id='{3}' class='btn btn-danger btn-sm' 
                                    data-photographer-id='{1}' data-request-id='{2}'
                                    onclick='rejectPhotographer({1}, {2})'
                                    onmouseover='this.style.transform=""scale(1.05)""'
                                    onmouseout='this.style.transform=""scale(1)""'>
                                ✗ Reject
                            </button>
                        </div>",
                        verifyButtonId, photoID, reqID, rejectButtonId);
                }
                else if (status == "Rejected")
                {
                    return "<span class='text-danger'>Rejected ✗</span>";
                }
                else
                {
                    return "<span class='text-muted'>No request</span>";
                }
            }
            catch (Exception ex)
            {
                LogError("GetActionButtonsTemplate", ex);
                return "<span class='text-danger'>Error loading actions</span>";
            }
        }

        private void LogError(string method, Exception ex)
        {
            try
            {
                // Log to console and/or file
                string errorMessage = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] ERROR in {1}: {2}",
                    DateTime.Now, method, ex.Message);

                // Safe JavaScript logging
                string safeMessage = HttpUtility.JavaScriptStringEncode(ex.Message);
                string safeMethod = HttpUtility.JavaScriptStringEncode(method);

                string script = string.Format(@"
                    try {{
                        console.error('ASP.NET Error in {0}: {1}');
                        console.error('Stack trace:', '{2}');
                    }} catch(e) {{
                        // Fallback - do nothing if console is not available
                    }}
                ", safeMethod, safeMessage, HttpUtility.JavaScriptStringEncode(ex.StackTrace ?? "No stack trace"));

                ClientScript.RegisterStartupScript(this.GetType(), "error" + DateTime.Now.Ticks, script, true);

                // You can also implement file logging here
                System.Diagnostics.Debug.WriteLine(errorMessage);
            }
            catch
            {
                // Prevent logging errors from causing more issues
            }
        }

        private void LogInfo(string message)
        {
            try
            {
                string logMessage = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] INFO: {1}",
                    DateTime.Now, message);

                string safeMessage = HttpUtility.JavaScriptStringEncode(message);

                string script = string.Format(@"
                    try {{
                        console.log('ASP.NET Info: {0}');
                    }} catch(e) {{
                        // Fallback - do nothing if console is not available
                    }}
                ", safeMessage);

                ClientScript.RegisterStartupScript(this.GetType(), "info" + DateTime.Now.Ticks, script, true);

                // You can also implement file logging here
                System.Diagnostics.Debug.WriteLine(logMessage);
            }
            catch
            {
                // Prevent logging errors from causing more issues
            }
        }

        #endregion
    }
}