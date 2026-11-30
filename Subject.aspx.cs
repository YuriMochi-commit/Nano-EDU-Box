using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace EDUBox
{
    public partial class Subject : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string gradeId = Request.QueryString["GradeId"];
                if (!PageHelpers.IsSafeId(gradeId))
                {
                    Response.Redirect("index.aspx");
                    return;
                }

                // Store grade id in hidden field so client-side doesn't need inline QueryString
                hdnSelectedGradeId.Value = gradeId;
                BindSubjects(gradeId);
            }
        }

        private void BindSubjects(string gradeId)
        {
            string[] cols = new string[] { "Subject", "Image" };
            string[] fields = new string[] { "name", "image" };
            DataTable dt;
            try
            {
                List<FbDoc> subjects = FirebaseService.Query("subjects", "gradeId", gradeId, null)
                    .OrderBy(s => s.Int("order"))
                    .ThenBy(s => s.Str("name"), StringComparer.CurrentCulture)
                    .ToList();
                dt = PageHelpers.ToTable(subjects, cols, fields);
            }
            catch (FirebaseException ex)
            {
                dt = PageHelpers.ToTable(new List<FbDoc>(), cols, fields);
                PageHelpers.ShowBanner(this, ex.Message);
            }
            rptSubjects.DataSource = dt;
            rptSubjects.DataBind();
        }

        protected void btnStartQuiz_Click(object sender, EventArgs e)
        {
            string gradeId = hdnSelectedGradeId.Value;
            string subjectName = hdnSelectedSubject.Value;
            string examPeriod = rblExamPeriod.SelectedValue;

            if (PageHelpers.IsSafeId(gradeId) && !string.IsNullOrWhiteSpace(subjectName) && !string.IsNullOrEmpty(examPeriod))
            {
                string redirectUrl = string.Format(
                    "Quiz.aspx?GradeId={0}&Subject={1}&ExamPeriod={2}",
                    Server.UrlEncode(gradeId),
                    Server.UrlEncode(subjectName),
                    Server.UrlEncode(examPeriod)
                );
                Response.Redirect(redirectUrl);
            }
            else
            {
                PageHelpers.ShowBanner(this, "Please choose a subject and an exam period first.");
            }
        }
    }
}
