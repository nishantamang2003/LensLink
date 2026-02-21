using System;
using System.Diagnostics;
using System.Web.UI;

namespace LensLink_2.Client
{
    public partial class ClientSite : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("ClientSite Master: Page_Load started");

                // Check if user is logged in
                //if (!Login.IsUserLoggedIn())
                //{
                //    Debug.WriteLine("ClientSite Master: User not logged in, redirecting to login");
                //    Response.Redirect("~/Login.aspx", false);
                //    Context.ApplicationInstance.CompleteRequest();
                //    return;
                //}

                //// Check if user is a client
                //string userType = Login.GetCurrentUserType();
                //Debug.WriteLine($"ClientSite Master: User type is: {userType}");

                //if (userType.ToLower() != "client")
                //{
                //    Debug.WriteLine($"ClientSite Master: Access denied. User type '{userType}' is not 'client'");
                //    Response.Redirect("~/Login.aspx", false);
                //    Context.ApplicationInstance.CompleteRequest();
                //    return;
                //}

                if (!IsPostBack)
                {
                    LoadUserInfo();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientSite Master: Error in Page_Load: {ex.Message}");
                Debug.WriteLine($"ClientSite Master: Stack trace: {ex.StackTrace}");
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private void LoadUserInfo()
        {
            try
            {
                Debug.WriteLine("ClientSite Master: LoadUserInfo started");

                // Get user information from session
                string firstName = Session["UserFirstName"]?.ToString() ?? "";
                string lastName = Session["UserLastName"]?.ToString() ?? "";
                string fullName = Session["UserFullName"]?.ToString() ?? "User";

                Debug.WriteLine($"ClientSite Master: User info - {firstName} {lastName}");

                // Set user name in navigation
                lblUserName.Text = fullName;

                // Set user initials for avatar
                string initials = "";
                if (!string.IsNullOrEmpty(firstName) && firstName.Length > 0)
                {
                    initials += firstName[0].ToString().ToUpper();
                }
                if (!string.IsNullOrEmpty(lastName) && lastName.Length > 0)
                {
                    initials += lastName[0].ToString().ToUpper();
                }
                if (string.IsNullOrEmpty(initials))
                {
                    initials = "U"; // Default to "U" for User
                }

                lblUserInitials.Text = initials;
                Debug.WriteLine($"ClientSite Master: User initials set to: {initials}");

                // TODO: Load message count and other user-specific data
                // LoadMessageCount();

                Debug.WriteLine("ClientSite Master: User info loaded successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientSite Master: Error loading user info: {ex.Message}");
                lblUserName.Text = "User";
                lblUserInitials.Text = "U";
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("ClientSite Master: Logout button clicked");
                Login.LogoutUser();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientSite Master: Error during logout: {ex.Message}");
                // Force redirect even if logout method fails
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        // Method to load unread message count (implement when messaging system is ready)
        private void LoadMessageCount()
        {
            try
            {
                // TODO: Implement when messaging system is available
                /*
                int userId = Login.GetCurrentUserID();
                // Query to get unread message count
                // If count > 0, set lblMessageCount.Text and make it visible
                */

                lblMessageCount.Visible = false; // Hide for now
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientSite Master: Error loading message count: {ex.Message}");
                lblMessageCount.Visible = false;
            }
        }
    }
}