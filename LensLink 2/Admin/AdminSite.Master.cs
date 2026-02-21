using System;
using System.Web;
using System.Web.UI;

namespace LensLink_2.Admin
{
    public partial class AdminSite : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Redirect if not logged in
            if (!IsAdminLoggedIn())
            {
                Response.Redirect("~/Login.aspx");
            }

            // Set session timeout (optional - 30 minutes)
            Session.Timeout = 30;
        }

        private bool IsAdminLoggedIn()
        {
            // Check if session exists and user type is admin
            return Session["UserID"] != null &&
                   Session["UserType"] != null &&
                   Session["UserType"].ToString().ToLower() == "admin";
        }

        protected string GetAdminName()
        {
            // Return admin name from session or default
            if (Session["UserFullName"] != null)
            {
                return Session["UserFullName"].ToString();
            }
            else if (Session["UserName"] != null)
            {
                return Session["UserName"].ToString();
            }
            else
            {
                return "Admin";
            }
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear all session data
                Session.Clear();
                Session.Abandon();

                // Clear authentication cookies if any
                if (Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    var sessionCookie = new HttpCookie("ASP.NET_SessionId", "");
                    sessionCookie.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(sessionCookie);
                }

                // Clear any authentication tickets
                if (Request.Cookies[".ASPXAUTH"] != null)
                {
                    var authCookie = new HttpCookie(".ASPXAUTH", "");
                    authCookie.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(authCookie);
                }

                // Optional: Log the logout activity
                LogUserActivity("Admin Logout", Session["UserID"]?.ToString());

                // Redirect to login page
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                // Log error and still redirect to login
                System.Diagnostics.Debug.WriteLine("Logout error: " + ex.Message);
                Response.Redirect("~/Login.aspx", false);
            }
        }

        private void LogUserActivity(string activity, string userId)
        {
            try
            {
                // Optional: Log user activity to database or file
                // You can implement your logging mechanism here
                string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {activity} - UserID: {userId ?? "Unknown"}";
                System.Diagnostics.Debug.WriteLine(logMessage);

                // Example: Write to application log or database
                // LogToDatabase(activity, userId, DateTime.Now);
            }
            catch (Exception ex)
            {
                // Don't throw error for logging issues
                System.Diagnostics.Debug.WriteLine("Logging error: " + ex.Message);
            }
        }

        // Optional: Method to check if session is about to expire
        protected bool IsSessionNearExpiry(int warningMinutes = 5)
        {
            if (Session.Timeout > 0)
            {
                var timeRemaining = Session.Timeout - warningMinutes;
                return timeRemaining <= warningMinutes;
            }
            return false;
        }

        // Optional: Method to extend session
        protected void ExtendSession()
        {
            if (IsAdminLoggedIn())
            {
                // Touch the session to extend it
                Session["LastActivity"] = DateTime.Now;
            }
        }
    }
}