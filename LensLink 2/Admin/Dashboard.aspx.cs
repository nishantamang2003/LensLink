using System;
using System.Configuration;
using System.Data.SqlClient;

namespace LensLink_2.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["LensLinkConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAdminInfo();
                LoadDashboardStats();
            }
        }

        private void LoadAdminInfo()
        {
            // Example: In real system, get admin name from session
            if (Session["AdminFullName"] != null)
            {
                lblAdminName.Text = Session["AdminFullName"].ToString();
            }
            else
            {
                lblAdminName.Text = "Super Admin";
            }
        }

        private void LoadDashboardStats()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Users
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users", conn))
                {
                    lblTotalUsers.Text = cmd.ExecuteScalar().ToString();
                }

                // Active Users
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE IsActive = 1", conn))
                {
                    lblActiveUsers.Text = cmd.ExecuteScalar().ToString();
                }

                // Total Bookings
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Bookings", conn))
                {
                    lblTotalBookings.Text = cmd.ExecuteScalar().ToString();
                }

                // Pending Bookings
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Bookings WHERE Status = 'Pending'", conn))
                {
                    lblPendingBookings.Text = cmd.ExecuteScalar().ToString();
                }
            }
        }
    }
}
