using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LensLink_2
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Any initialization code can go here
                LoadPageData();
            }
        }

        private void LoadPageData()
        {
            // Initialize any data for the page
            // This could include loading dynamic content, user preferences, etc.
        }

        // Carousel button event handlers
        protected void btnDiscoverMore1_Click(object sender, EventArgs e)
        {
            // Redirect to services or about page
            Response.Redirect("~/Services.aspx");
        }

        protected void btnPortfolio_Click(object sender, EventArgs e)
        {
            // Redirect to portfolio/gallery page
            Response.Redirect("~/Gallery.aspx");
        }

        protected void btnBookNow_Click(object sender, EventArgs e)
        {
            // Redirect to booking page
            Response.Redirect("~/Booking.aspx");
        }

        // Service section button handler
        protected void btnViewAllServices_Click(object sender, EventArgs e)
        {
            // Redirect to services page
            Response.Redirect("~/Services.aspx");
        }

        // Gallery section button handler
        protected void btnViewFullGallery_Click(object sender, EventArgs e)
        {
            // Redirect to full gallery page
            Response.Redirect("~/Gallery.aspx");
        }

        // Call to action button handlers
        protected void btnBookSession_Click(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserID"] != null)
            {
                // User is logged in, redirect to booking page
                Response.Redirect("~/Booking.aspx");
            }
            else
            {
                // User not logged in, redirect to login with return URL
                Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode("~/Booking.aspx"));
            }
        }

        protected void btnContactUs_Click(object sender, EventArgs e)
        {
            // Redirect to contact page
            Response.Redirect("~/Contact.aspx");
        }
    }
}