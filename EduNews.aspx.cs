using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;

namespace EDUBox
{
    /// <summary>Public page: shows the education information that an admin approved (collection "eduNews").</summary>
    public partial class EduNews : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindNews();
            }
        }

        private void BindNews()
        {
            DataTable dt = new DataTable();
            foreach (string c in new string[] { "title", "topic", "summary", "date", "sourcesHtml" })
            {
                dt.Columns.Add(c, typeof(string));
            }

            try
            {
                List<FbDoc> items = FirebaseService.GetAll("eduNews")
                    .OrderByDescending(x => x.Str("createdAt"))
                    .Take(30)
                    .ToList();

                foreach (FbDoc n in items)
                {
                    string when = n.Str("createdAt");
                    if (when.Length >= 10) { when = when.Substring(0, 10); }
                    dt.Rows.Add(n.Str("title"), n.Str("topic"), n.Str("summary"), when, PageHelpers.SourcesHtml(n.Str("sources")));
                }
            }
            catch (FirebaseException ex)
            {
                PageHelpers.ShowBanner(this, ex.Message);
            }

            rptNews.DataSource = dt;
            rptNews.DataBind();
            lblNone.Visible = dt.Rows.Count == 0;
        }
    }
}
