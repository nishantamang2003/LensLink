using System;
using System.Web.UI;

namespace LensLink_2.User
{
    public partial class Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGetStarted_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx"); // adjust path if your login page is in another folder
        }
    }
}
