using System;
using System.Net;
using System.Net.Mail;

namespace LensLink_2
{
    public partial class site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HighlightActiveLink();
            }
        }

        private void HighlightActiveLink()
        {
            string currentPage = Request.Url.AbsolutePath.ToLower();

            if (currentPage.Contains("/user/index.aspx"))
                lnkHome.Attributes["class"] = "active";
            else if (currentPage.Contains("/user/explore.aspx"))
                lnkExplore.Attributes["class"] = "active";
            
            else if (currentPage.Contains("/user/about.aspx"))
                lnkAbout.Attributes["class"] = "active";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("/Login.aspx");
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string message = txtMessage.Text.Trim();

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("yourEmail@gmail.com");
                mail.To.Add("yourEmail@gmail.com");
                mail.Subject = "New Contact Form Submission - LensLink";
                mail.Body = $"Name: {name}\nEmail: {email}\nMessage:\n{message}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("yourEmail@gmail.com", "yourAppPassword");
                smtp.EnableSsl = true;
                smtp.Send(mail);

                lblStatus.Text = "✅ Your message has been sent successfully!";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                txtName.Text = "";
                txtEmail.Text = "";
                txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Failed to send: " + ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
