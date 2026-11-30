using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;

namespace EDUBox
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrades();
            }
        }

        private void BindGrades()
        {
            DataTable dt = new DataTable();
            try
            {
                List<FbDoc> grades = FirebaseService.GetAll("grades")
                    .OrderBy(g => g.Int("order"))
                    .ThenBy(g => g.Str("name"), StringComparer.CurrentCulture)
                    .ToList();
                dt = PageHelpers.ToTable(grades, new string[] { "Grade", "image" }, new string[] { "name", "image" });
            }
            catch (FirebaseException ex)
            {
                dt = PageHelpers.ToTable(new List<FbDoc>(), new string[] { "Grade", "image" }, new string[] { "name", "image" });
                PageHelpers.ShowBanner(this, ex.Message);
            }
            rptGrades.DataSource = dt;
            rptGrades.DataBind();
        }
    }
}
