using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;

namespace EDUBox
{
    public partial class Typing : System.Web.UI.Page
    {
        private static readonly string[] Cols = new string[] { "Type", "image", "Typename" };
        private static readonly string[] Fields = new string[] { "type", "image", "typename" };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTypes();
            }
        }

        private void BindTypes()
        {
            DataTable dt;
            try
            {
                List<FbDoc> items = FirebaseService.GetAll("typing")
                    .OrderBy(t => t.Int("order"))
                    .ToList();
                dt = PageHelpers.ToTable(items, Cols, Fields);
            }
            catch (FirebaseException ex)
            {
                dt = PageHelpers.ToTable(new List<FbDoc>(), Cols, Fields);
                PageHelpers.ShowBanner(this, ex.Message);
            }
            rptGrades.DataSource = dt;
            rptGrades.DataBind();
        }
    }
}
