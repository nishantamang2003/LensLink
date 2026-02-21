using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;

namespace LensLink_2.Admin
{
    public partial class Bookings : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStatistics();
                BindBookingsGrid();
                SetDefaultDates();
            }
        }

        private void SetDefaultDates()
        {
            txtDateFrom.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            txtDateTo.Text = DateTime.Today.ToString("yyyy-MM-dd");
        }

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Bookings
                    string totalQuery = "SELECT COUNT(*) FROM Bookings";
                    using (SqlCommand cmd = new SqlCommand(totalQuery, conn))
                    {
                        lblTotalBookings.Text = cmd.ExecuteScalar().ToString();
                    }

                    // Pending Bookings
                    string pendingQuery = "SELECT COUNT(*) FROM Bookings WHERE Status = 'Pending'";
                    using (SqlCommand cmd = new SqlCommand(pendingQuery, conn))
                    {
                        lblPendingBookings.Text = cmd.ExecuteScalar().ToString();
                    }

                    // Confirmed Bookings
                    string confirmedQuery = "SELECT COUNT(*) FROM Bookings WHERE Status = 'Confirmed'";
                    using (SqlCommand cmd = new SqlCommand(confirmedQuery, conn))
                    {
                        lblConfirmedBookings.Text = cmd.ExecuteScalar().ToString();
                    }

                    // Today's Bookings
                    string todayQuery = @"SELECT COUNT(*) FROM Bookings 
                                WHERE CAST(EventDate AS DATE) = CAST(GETDATE() AS DATE)
                                AND Status IN ('Pending', 'Confirmed')";
                    using (SqlCommand cmd = new SqlCommand(todayQuery, conn))
                    {
                        lblTodayBookings.Text = cmd.ExecuteScalar().ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading statistics: " + ex.Message, "error");
            }
        }

        private void BindBookingsGrid()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = BuildBookingsQuery();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters for filtering
                        AddFilterParameters(cmd);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            gvBookings.DataSource = dt;
                            gvBookings.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading bookings: " + ex.Message, "error");
            }
        }

        private string BuildBookingsQuery()
        {
            StringBuilder query = new StringBuilder();
            query.Append(@"
                SELECT 
                    b.BookingID,
                    b.ClientID,
                    cp.FirstName + ' ' + cp.LastName AS ClientName,
                    b.PhotographerID,
                    pp.FirstName + ' ' + pp.LastName AS PhotographerName,
                    b.CategoryID,
                    c.CategoryName,
                    b.EventDate,
                    b.StartTime,
                    b.EndTime,
                    b.Duration,
                    b.Location,
                    b.EventType,
                    b.Description,
                    b.ClientBudget,
                    b.QuotedPrice,
                    b.FinalPrice,
                    b.Status,
                    b.PaymentStatus,
                    b.BookingDate,
                    b.ConfirmedAt,
                    b.CompletedAt,
                    b.CancelledAt,
                    b.CancellationReason,
                    b.SpecialRequests
                FROM Bookings b
                LEFT JOIN ClientProfiles cp ON b.ClientID = cp.ClientID
                LEFT JOIN PhotographerProfiles pp ON b.PhotographerID = pp.PhotographerID
                LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
                WHERE 1=1
            ");

            // Add status filter
            if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
            {
                query.Append(" AND b.Status = @StatusFilter");
            }

            // Add date range filter
            if (!string.IsNullOrEmpty(txtDateFrom.Text))
            {
                query.Append(" AND b.EventDate >= @DateFrom");
            }

            if (!string.IsNullOrEmpty(txtDateTo.Text))
            {
                query.Append(" AND b.EventDate <= @DateTo");
            }

            // Add search filter
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query.Append(" AND (b.EventType LIKE @Search OR b.Location LIKE @Search OR b.Description LIKE @Search)");
            }

            // Add sorting
            string sortExpression = ViewState["SortExpression"] as string;
            string sortDirection = ViewState["SortDirection"] as string;

            if (!string.IsNullOrEmpty(sortExpression))
            {
                query.Append($" ORDER BY {sortExpression}");
                if (!string.IsNullOrEmpty(sortDirection))
                {
                    query.Append($" {sortDirection}");
                }
            }
            else
            {
                query.Append(" ORDER BY b.EventDate DESC");
            }

            return query.ToString();
        }

        private void AddFilterParameters(SqlCommand cmd)
        {
            if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@StatusFilter", ddlStatusFilter.SelectedValue);
            }

            if (!string.IsNullOrEmpty(txtDateFrom.Text))
            {
                cmd.Parameters.AddWithValue("@DateFrom", DateTime.Parse(txtDateFrom.Text));
            }

            if (!string.IsNullOrEmpty(txtDateTo.Text))
            {
                cmd.Parameters.AddWithValue("@DateTo", DateTime.Parse(txtDateTo.Text).AddDays(1));
            }

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");
            }
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindBookingsGrid();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindBookingsGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlStatusFilter.SelectedIndex = 0;
            txtDateFrom.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            txtDateTo.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtSearch.Text = "";
            pnlStatusUpdate.Visible = false;
            BindBookingsGrid();
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetBookingsForExport();
                ExportToCSV(dt, "BookingsReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting data: " + ex.Message, "error");
            }
        }

        private DataTable GetBookingsForExport()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        b.BookingID,
                        cp.FirstName + ' ' + cp.LastName AS ClientName,
                        pp.FirstName + ' ' + pp.LastName AS PhotographerName,
                        c.CategoryName,
                        b.EventType,
                        b.EventDate,
                        b.StartTime,
                        b.EndTime,
                        b.Duration,
                        b.Location,
                        b.Status,
                        b.PaymentStatus,
                        b.ClientBudget,
                        b.QuotedPrice,
                        b.FinalPrice,
                        b.BookingDate,
                        b.SpecialRequests
                    FROM Bookings b
                    LEFT JOIN ClientProfiles cp ON b.ClientID = cp.ClientID
                    LEFT JOIN PhotographerProfiles pp ON b.PhotographerID = pp.PhotographerID
                    LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
                    WHERE 1=1";

                // Add filters
                if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                {
                    query += " AND b.Status = @StatusFilter";
                }

                if (!string.IsNullOrEmpty(txtDateFrom.Text))
                {
                    query += " AND b.EventDate >= @DateFrom";
                }

                if (!string.IsNullOrEmpty(txtDateTo.Text))
                {
                    query += " AND b.EventDate <= @DateTo";
                }

                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    query += " AND (b.EventType LIKE @Search OR b.Location LIKE @Search)";
                }

                query += " ORDER BY b.EventDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@StatusFilter", ddlStatusFilter.SelectedValue);
                    }

                    if (!string.IsNullOrEmpty(txtDateFrom.Text))
                    {
                        cmd.Parameters.AddWithValue("@DateFrom", DateTime.Parse(txtDateFrom.Text));
                    }

                    if (!string.IsNullOrEmpty(txtDateTo.Text))
                    {
                        cmd.Parameters.AddWithValue("@DateTo", DateTime.Parse(txtDateTo.Text).AddDays(1));
                    }

                    if (!string.IsNullOrEmpty(txtSearch.Text))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");
                    }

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
            string[] headers = { "Booking ID", "Client", "Photographer", "Event Type",
                               "Category", "Event Date", "Start Time", "End Time",
                               "Duration", "Location", "Status", "Payment Status",
                               "Client Budget", "Quoted Price", "Final Price",
                               "Booking Date", "Special Requests" };
            sb.AppendLine(string.Join(",", headers.Select(h => "\"" + h + "\"")));

            // Add data rows
            foreach (DataRow row in dt.Rows)
            {
                List<string> values = new List<string>();
                values.Add("\"" + row["BookingID"].ToString() + "\"");
                values.Add("\"" + row["ClientName"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["PhotographerName"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + row["EventType"].ToString().Replace("\"", "\"\"") + "\"");
                values.Add("\"" + (row["CategoryName"] != DBNull.Value ? row["CategoryName"].ToString().Replace("\"", "\"\"") : "") + "\"");
                values.Add("\"" + (row["EventDate"] != DBNull.Value ? DateTime.Parse(row["EventDate"].ToString()).ToString("yyyy-MM-dd") : "") + "\"");
                values.Add("\"" + (row["StartTime"] != DBNull.Value ? TimeSpan.Parse(row["StartTime"].ToString()).ToString(@"hh\:mm") : "") + "\"");
                values.Add("\"" + (row["EndTime"] != DBNull.Value ? TimeSpan.Parse(row["EndTime"].ToString()).ToString(@"hh\:mm") : "") + "\"");
                values.Add("\"" + (row["Duration"] != DBNull.Value ? row["Duration"].ToString() + " mins" : "") + "\"");
                values.Add("\"" + (row["Location"] != DBNull.Value ? row["Location"].ToString().Replace("\"", "\"\"").Replace("\n", " ").Replace("\r", " ") : "") + "\"");
                values.Add("\"" + row["Status"].ToString() + "\"");
                values.Add("\"" + row["PaymentStatus"].ToString() + "\"");
                values.Add("\"" + (row["ClientBudget"] != DBNull.Value ? string.Format("{0:N2}", row["ClientBudget"]) : "") + "\"");
                values.Add("\"" + (row["QuotedPrice"] != DBNull.Value ? string.Format("{0:N2}", row["QuotedPrice"]) : "") + "\"");
                values.Add("\"" + (row["FinalPrice"] != DBNull.Value ? string.Format("{0:N2}", row["FinalPrice"]) : "") + "\"");
                values.Add("\"" + (row["BookingDate"] != DBNull.Value ? DateTime.Parse(row["BookingDate"].ToString()).ToString("yyyy-MM-dd HH:mm") : "") + "\"");
                values.Add("\"" + (row["SpecialRequests"] != DBNull.Value ? row["SpecialRequests"].ToString().Replace("\"", "\"\"").Replace("\n", " ").Replace("\r", " ") : "") + "\"");

                sb.AppendLine(string.Join(",", values));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.Write(sb.ToString());
            Response.End();
        }

        protected void gvBookings_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBookings.PageIndex = e.NewPageIndex;
            BindBookingsGrid();
        }

        protected void gvBookings_Sorting(object sender, GridViewSortEventArgs e)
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

            BindBookingsGrid();
        }

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int bookingId = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "EditBooking":
                    EditBooking(bookingId);
                    break;

                case "DeleteBooking":
                    DeleteBooking(bookingId);
                    break;
            }
        }

        protected void gvBookings_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;
                string status = drv["Status"].ToString();
                DateTime? eventDate = drv["EventDate"] as DateTime?;
                string paymentStatus = drv["PaymentStatus"].ToString();

                // Add CSS class based on booking status
                if (eventDate.HasValue)
                {
                    if (eventDate.Value.Date < DateTime.Today && (status == "Pending" || status == "Confirmed"))
                    {
                        e.Row.CssClass = "past-due-event";
                    }
                    else if (eventDate.Value.Date == DateTime.Today && status == "Confirmed")
                    {
                        e.Row.CssClass = "upcoming-event";
                    }
                }
            }
        }

        private void EditBooking(int bookingId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            b.BookingID, 
                            b.Status,
                            b.EventType,
                            b.EventDate,
                            b.StartTime,
                            cp.FirstName + ' ' + cp.LastName as ClientName,
                            pp.FirstName + ' ' + pp.LastName as PhotographerName
                        FROM Bookings b
                        LEFT JOIN ClientProfiles cp ON b.ClientID = cp.ClientID
                        LEFT JOIN PhotographerProfiles pp ON b.PhotographerID = pp.PhotographerID
                        WHERE b.BookingID = @BookingID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookingID", bookingId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate edit form
                                hfSelectedBookingID.Value = bookingId.ToString();
                                lblEditBookingID.Text = "#" + reader["BookingID"].ToString();
                                lblEditCustomer.Text = reader["ClientName"].ToString();
                                lblEditPhotographer.Text = reader["PhotographerName"].ToString();
                                lblEditEventType.Text = reader["EventType"].ToString();
                                lblEditEventDate.Text = FormatDate(reader["EventDate"]) + " at " + FormatTime(reader["StartTime"]);
                                lblCurrentStatus.Text = reader["Status"].ToString();
                                ddlNewStatus.SelectedValue = reader["Status"].ToString();

                                // Show update panel
                                pnlStatusUpdate.Visible = true;

                                // Scroll to update panel
                                ScriptManager.RegisterStartupScript(this, GetType(), "scrollToUpdate",
                                    "document.getElementById('" + pnlStatusUpdate.ClientID + "').scrollIntoView({behavior: 'smooth'});", true);
                            }
                            else
                            {
                                ShowMessage("Booking not found.", "error");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading booking details: " + ex.Message, "error");
            }
        }

        private void DeleteBooking(int bookingId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string deleteQuery = "DELETE FROM Bookings WHERE BookingID = @BookingID";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        conn.Open();
                        cmd.Parameters.AddWithValue("@BookingID", bookingId);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Booking deleted successfully!", "success");
                            LoadStatistics();
                            BindBookingsGrid();

                            // Hide update panel if it was for this booking
                            if (hfSelectedBookingID.Value == bookingId.ToString())
                            {
                                pnlStatusUpdate.Visible = false;
                            }
                        }
                        else
                        {
                            ShowMessage("Error: Booking not found.", "error");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting booking: " + ex.Message, "error");
            }
        }

        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                int bookingId = Convert.ToInt32(hfSelectedBookingID.Value);
                string newStatus = ddlNewStatus.SelectedValue;
                string notes = txtStatusNotes.Text.Trim();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // First get current status to validate transition
                    string currentStatus = "";
                    string getStatusQuery = "SELECT Status FROM Bookings WHERE BookingID = @BookingID";
                    using (SqlCommand getCmd = new SqlCommand(getStatusQuery, conn))
                    {
                        getCmd.Parameters.AddWithValue("@BookingID", bookingId);
                        currentStatus = getCmd.ExecuteScalar()?.ToString();
                    }

                    if (string.IsNullOrEmpty(currentStatus))
                    {
                        ShowMessage("Booking not found.", "error");
                        return;
                    }

                    // Validate status transition (example: can't go from Cancelled to Confirmed)
                    if (currentStatus == "Cancelled" && newStatus != "Cancelled")
                    {
                        ShowMessage("Cannot change status from Cancelled.", "error");
                        return;
                    }

                    string updateQuery = @"
                        UPDATE Bookings 
                        SET Status = @Status,
                            SpecialRequests = CASE 
                                WHEN @Notes = '' THEN SpecialRequests 
                                WHEN SpecialRequests IS NULL OR SpecialRequests = '' THEN @Notes
                                ELSE SpecialRequests + CHAR(13) + CHAR(10) + '--- Status Update ---' + CHAR(13) + CHAR(10) + @Notes
                            END";

                    // Add timestamp columns based on status
                    switch (newStatus)
                    {
                        case "Confirmed":
                            updateQuery += ", ConfirmedAt = GETDATE()";
                            break;
                        case "Completed":
                            updateQuery += ", CompletedAt = GETDATE()";
                            // Auto-set payment to Paid if completing
                            updateQuery += ", PaymentStatus = 'Paid'";
                            break;
                        case "Cancelled":
                            updateQuery += ", CancelledAt = GETDATE()";
                            break;
                    }

                    updateQuery += " WHERE BookingID = @BookingID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@BookingID", bookingId);
                        cmd.Parameters.AddWithValue("@Notes", notes);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage($"Booking status updated to '{newStatus}' successfully!", "success");
                            LogStatusChange(bookingId, currentStatus, newStatus, notes, conn);
                            LoadStatistics();
                            BindBookingsGrid();
                            pnlStatusUpdate.Visible = false;
                        }
                        else
                        {
                            ShowMessage("Error: Booking not found or could not be updated.", "error");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating booking status: " + ex.Message, "error");
            }
        }

        protected void btnCancelUpdate_Click(object sender, EventArgs e)
        {
            pnlStatusUpdate.Visible = false;
            txtStatusNotes.Text = "";
            hfSelectedBookingID.Value = "";
        }

        private void LogStatusChange(int bookingId, string currentStatus, string newStatus, string notes, SqlConnection conn)
        {
            try
            {
                string logQuery = @"
                    INSERT INTO BookingStatusLog (BookingID, PreviousStatus, NewStatus, ChangeNotes, ChangedBy, ChangedDate)
                    VALUES (@BookingID, @PreviousStatus, @NewStatus, @Notes, @ChangedBy, GETDATE())";

                using (SqlCommand logCmd = new SqlCommand(logQuery, conn))
                {
                    logCmd.Parameters.AddWithValue("@BookingID", bookingId);
                    logCmd.Parameters.AddWithValue("@PreviousStatus", currentStatus);
                    logCmd.Parameters.AddWithValue("@NewStatus", newStatus);
                    logCmd.Parameters.AddWithValue("@Notes", notes ?? "");
                    logCmd.Parameters.AddWithValue("@ChangedBy", Session["AdminUserName"]?.ToString() ?? "Admin");

                    logCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the main operation
            }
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

        protected string FormatCurrency(object amount)
        {
            if (amount != null && decimal.TryParse(amount.ToString(), out decimal value))
            {
                return value.ToString("C2");
            }
            return "$0.00";
        }

        protected string FormatDate(object date)
        {
            if (date != null && DateTime.TryParse(date.ToString(), out DateTime dateValue))
            {
                return dateValue.ToString("MMM dd, yyyy");
            }
            return "";
        }

        protected string FormatTime(object time)
        {
            if (time != null && TimeSpan.TryParse(time.ToString(), out TimeSpan timeValue))
            {
                string period = timeValue.Hours >= 12 ? "PM" : "AM";
                int displayHour = timeValue.Hours == 0 ? 12 : (timeValue.Hours > 12 ? timeValue.Hours - 12 : timeValue.Hours);
                return $"{displayHour}:{timeValue.Minutes:D2} {period}";
            }
            return "";
        }
    }
}