using System;
using System.Web;
using System.Web.UI;

namespace EDUBox
{
    public partial class LoginForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (Request.QueryString["logout"] == "1")
            {
                Session.Clear();
                Session.Abandon();
                return;
            }

            // Already signed in as admin? Go straight to the dashboard.
            if (Session["FbSession"] is FbSession && Session["AdminName"] != null)
            {
                Response.Redirect("AdminDashBoard.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (email.Length == 0 || password.Length == 0)
            {
                lblError.Text = "Please enter your email and password.";
                return;
            }

            try
            {
                FbSession s = FirebaseService.SignIn(email, password);

                // A Firebase account alone is not enough: it must also be listed in the "admins" collection.
                FbDoc admin = FirebaseService.Get("admins", s.Uid, s.IdToken);
                if (admin == null)
                {
                    lblError.Text = "This account is not an administrator.";
                    return;
                }

                Session.Clear();
                Session["FbSession"] = s;
                string name = admin.Str("name");
                Session["AdminName"] = HttpUtility.HtmlEncode(name.Length > 0 ? name : s.Email);

                Response.Redirect("AdminDashBoard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (FirebaseException ex)
            {
                lblError.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }
    }
}
