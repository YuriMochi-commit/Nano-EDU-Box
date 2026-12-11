using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;

namespace EDUBox
{
    public partial class AdminDashBoard : System.Web.UI.Page
    {
        private static readonly string[] AllowedImageTypes = new string[] { ".png", ".jpg", ".jpeg", ".gif", ".webp" };
        private static readonly string[] ValidTestCodes = new string[] { "M1", "M2", "M3", "FN" };

        /// <summary>The signed-in admin's Firebase token (refreshed automatically); null = not signed in.</summary>
        private string Token
        {
            get { return FirebaseService.AdminToken(Session); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Everything on this page needs a signed-in admin. (The old page had no protection at all.)
            if (Token == null)
            {
                Response.Redirect("LoginForm.aspx");
                return;
            }

            if (!IsPostBack)
            {
                Run(delegate
                {
                    LoadDashboardCounts();
                    LoadGenGradeList();
                    LoadViewGradeList();
                    BindGrades();
                    BindGradesForSubjects();
                });
                hfActiveSection.Value = "dashboard";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowDefault", "showSection('dashboard');", true);
            }
            else
            {
                string activeSection = hfActiveSection.Value;
                if (!string.IsNullOrEmpty(activeSection) && activeSection.All(c => char.IsLetterOrDigit(c) || c == '-'))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "showSection", "showSection('" + activeSection + "');", true);
                }
            }
        }

        /// <summary>Run Firebase work; show a readable message instead of a yellow error page.</summary>
        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (FirebaseException ex)
            {
                PageHelpers.Alert(this, ex.Message);
            }
        }

        // =====================================================================
        // helpers
        // =====================================================================

        private List<FbDoc> AllGrades()
        {
            return FirebaseService.GetAll("grades", Token)
                .OrderBy(g => g.Int("order"))
                .ThenBy(g => g.Str("name"), StringComparer.CurrentCulture)
                .ToList();
        }

        private List<FbDoc> SubjectsOfGrade(string gradeId)
        {
            return FirebaseService.Query("subjects", "gradeId", gradeId, Token)
                .OrderBy(s => s.Int("order"))
                .ThenBy(s => s.Str("name"), StringComparer.CurrentCulture)
                .ToList();
        }

        private static void FillList(DropDownList ddl, IEnumerable<FbDoc> docs, string textField, string placeholder)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem(placeholder, "0"));
            foreach (FbDoc d in docs)
            {
                ddl.Items.Add(new ListItem(d.Str(textField).Trim(), d.Id));
            }
        }

        private static bool HasChoice(string value)
        {
            return !string.IsNullOrEmpty(value) && value != "0";
        }

        /// <summary>Delete every question of a subject.</summary>
        private void DeleteQuestionsOfSubject(string subjectId)
        {
            List<string> ids = FirebaseService.Query("questions", "subjectId", subjectId, Token).Select(q => q.Id).ToList();
            if (ids.Count > 0) { FirebaseService.DeleteMany("questions", ids, Token); }
        }

        private void DeleteSubjectCascade(string subjectId)
        {
            DeleteQuestionsOfSubject(subjectId);
            FirebaseService.Delete("subjects", subjectId, Token);
        }

        private int CountOf(string collection)
        {
            try { return FirebaseService.Count(collection, Token); }
            catch (FirebaseException) { return FirebaseService.GetAll(collection, Token).Count; }
        }

        private void LoadDashboardCounts()
        {
            List<FbDoc> questions = FirebaseService.GetAll("questions", Token);
            lblQuestionsCount.Text = questions.Count.ToString();
            lblGradeCount.Text = CountOf("grades").ToString();
            lblSubjectCount.Text = CountOf("subjects").ToString();

            try
            {
                VisitTracker.Summary v = VisitTracker.Load(Token);
                lblVisitorsToday.Text = v.VisitorsToday.ToString();
                lblVisitors7.Text = v.Visitors7.ToString();
                lblVisitsTotal.Text = v.TotalVisits.ToString();
                System.Text.StringBuilder rows = new System.Text.StringBuilder();
                foreach (VisitTracker.DayStat d in v.Days)
                {
                    rows.Append("<tr style=\"border-bottom:1px solid #eee;\"><td style=\"padding:6px;\">").Append(d.Day)
                        .Append("</td><td style=\"padding:6px;\">").Append(d.Visitors)
                        .Append("</td><td style=\"padding:6px;\">").Append(d.Visits).Append("</td></tr>");
                }
                litVisitDays.Text = rows.ToString();
            }
            catch (Exception ex)
            {
                lblVisitMsg.Text = "Visitor numbers could not be loaded: " + Server.HtmlEncode(ex.Message)
                    + " (did you publish the new firestore.rules?)";
            }

            // "monthly tests" = number of different (subject, test) pairs that have questions
            lblMonthlyTestCount.Text = questions
                .Select(q => q.Str("subjectId") + "|" + q.Str("testCode"))
                .Distinct()
                .Count()
                .ToString();
        }

        private void RefreshGradeDependentLists()
        {
            LoadGenGradeList();
            LoadViewGradeList();
            BindGradesForSubjects();
            LoadDashboardCounts();
        }

        // =====================================================================
        // starter data
        // =====================================================================

        protected void btnSeed_Click(object sender, EventArgs e)
        {
            hfActiveSection.Value = "dashboard";
            Run(delegate
            {
                lblSeedMsg.ForeColor = System.Drawing.Color.Green;
                lblSeedMsg.Text = HttpUtility.HtmlEncode(SeedData.Run(Token));
                BindGrades();
                RefreshGradeDependentLists();
            });
        }

        // =====================================================================
        // Add one question
        // =====================================================================

        private void LoadGenGradeList()
        {
            FillList(ddlGenGrade, AllGrades(), "name", "--Select Grade--");
            ddlGenSubject.Items.Clear();
            ddlGenSubject.Items.Add(new ListItem("--Select Subject--", "0"));
        }

        protected void ddlGenGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfActiveSection.Value = "quiz-add";
            Run(delegate
            {
                if (HasChoice(ddlGenGrade.SelectedValue))
                {
                    FillList(ddlGenSubject, SubjectsOfGrade(ddlGenGrade.SelectedValue), "name", "--Select Subject--");
                }
                else
                {
                    ddlGenSubject.Items.Clear();
                    ddlGenSubject.Items.Add(new ListItem("--Select Subject--", "0"));
                }
            });
        }

        /// <summary>Save an uploaded picture into /Uploads and return its app-relative url, or "" if none/invalid.</summary>
        private string SaveUploadedImage(FileUpload upload)
        {
            if (!upload.HasFile) { return ""; }

            string ext = Path.GetExtension(upload.FileName).ToLowerInvariant();
            if (Array.IndexOf(AllowedImageTypes, ext) < 0)
            {
                throw new FirebaseException("Only picture files (png, jpg, gif, webp) can be uploaded.");
            }

            string folder = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(folder)) { Directory.CreateDirectory(folder); }

            // random name: no overwriting, no odd characters, no path tricks
            string fileName = Guid.NewGuid().ToString("N") + ext;
            upload.SaveAs(Path.Combine(folder, fileName));
            return "~/Uploads/" + fileName;
        }

        protected void btnAddGen_Click(object sender, EventArgs e)
        {
            hfActiveSection.Value = "quiz-add";
            Run(delegate
            {
                string gradeId = ddlGenGrade.SelectedValue;
                string subjectId = ddlGenSubject.SelectedValue;
                string questionText = txtQuestion.Text.Trim();
                string optionA = txtChoice1.Text.Trim();
                string optionB = txtChoice2.Text.Trim();
                string correctAnswer = txtAnswer.Text.Trim();

                // The old code said "Quiz added successfully!" even when nothing was saved.
                if (!HasChoice(gradeId) || !HasChoice(subjectId))
                {
                    PageHelpers.Alert(this, "Please choose a grade and a subject first.");
                    return;
                }
                if (questionText.Length == 0 || optionA.Length == 0 || optionB.Length == 0 || correctAnswer.Length == 0)
                {
                    PageHelpers.Alert(this, "Please fill in the question, both choices and the answer.");
                    return;
                }

                Dictionary<string, object> f = new Dictionary<string, object>();
                f["gradeId"] = gradeId;
                f["subjectId"] = subjectId;
                f["subject"] = ddlGenSubject.SelectedItem.Text;
                f["testCode"] = ddlGenMonth.SelectedValue;
                f["questionText"] = questionText;
                f["optionA"] = optionA;
                f["optionB"] = optionB;
                f["correctAnswer"] = correctAnswer;
                f["image"] = SaveUploadedImage(fuGenImage);
                FirebaseService.Create("questions", null, f, Token);

                // keep grade/subject/month selected so several questions can be added quickly
                txtQuestion.Text = "";
                txtChoice1.Text = "";
                txtChoice2.Text = "";
                txtAnswer.Text = "";
                LoadDashboardCounts();
                PageHelpers.Alert(this, "Quiz added successfully!");
            });
        }

        // =====================================================================
        // Excel import  (columns: Grade | Subject | Test (M1/M2/M3/FN) | Question | Option 1 | Option 2 | Correct answer)
        // =====================================================================

        private static string NormalizeTestCode(string raw)
        {
            string t = (raw ?? "").Trim();
            if (t.Length == 0) { return "M1"; }
            string up = t.ToUpperInvariant();
            if (Array.IndexOf(ValidTestCodes, up) >= 0) { return up; }
            if (t.StartsWith("ပထမ")) { return "M1"; }
            if (t.StartsWith("ဒုတိယ")) { return "M2"; }
            if (t.StartsWith("တတိယ")) { return "M3"; }
            if (t.StartsWith("နောက်ဆုံး")) { return "FN"; }
            return null;
        }

        private static string Cell(IXLWorksheet ws, int row, int col)
        {
            IXLCell c = ws.Cell(row, col);
            string v = null;
            try { v = c.GetValue<string>(); }
            catch (Exception)
            {
                // formula errors (#NAME?, #N/A ...) or text beginning with "=" cannot be read as a string
                try { v = c.GetFormattedString(); }
                catch (Exception) { v = null; }
            }
            if (v != null && v.StartsWith("#") && v.EndsWith("?")) { v = null; }   // "#NAME?" style leftovers
            return v == null ? "" : v.Trim();
        }

        private static int NumberIn(string text)
        {
            string digits = new string(text.Where(char.IsDigit).ToArray());
            int n;
            return int.TryParse(digits, out n) ? n : 0;
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            hfActiveSection.Value = "excel-upload-section";
            lblMsg.ForeColor = System.Drawing.Color.Red;

            if (!fuExcel.HasFile)
            {
                lblMsg.Text = "Please upload an Excel file.";
                return;
            }
            if (!fuExcel.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                lblMsg.Text = "Please upload an .xlsx file (Excel 2007 or newer).";
                return;
            }

            Server.ScriptTimeout = 600;

            string uploadsFolder = Server.MapPath("~/ExcelUploads/");
            if (!Directory.Exists(uploadsFolder)) { Directory.CreateDirectory(uploadsFolder); }
            string filePath = Path.Combine(uploadsFolder, Guid.NewGuid().ToString("N") + ".xlsx");

            try
            {
                fuExcel.SaveAs(filePath);

                // existing grades / subjects are looked up once instead of once per row
                List<FbDoc> grades = FirebaseService.GetAll("grades", Token);
                Dictionary<string, List<FbDoc>> subjectsByGrade = new Dictionary<string, List<FbDoc>>();
                foreach (FbDoc s in FirebaseService.GetAll("subjects", Token))
                {
                    string gid = s.Str("gradeId");
                    if (!subjectsByGrade.ContainsKey(gid)) { subjectsByGrade[gid] = new List<FbDoc>(); }
                    subjectsByGrade[gid].Add(s);
                }

                List<string> questionIds = new List<string>();
                List<Dictionary<string, object>> questionDocs = new List<Dictionary<string, object>>();
                int skipped = 0;
                string firstProblem = "";

                using (XLWorkbook workbook = new XLWorkbook(filePath))
                {
                    IXLWorksheet ws = workbook.Worksheets.First();
                    IXLRow lastRow = ws.LastRowUsed();
                    if (lastRow == null)
                    {
                        lblMsg.Text = "Excel file has no data.";
                        return;
                    }
                    int rowCount = lastRow.RowNumber();

                    for (int row = 2; row <= rowCount; row++)      // row 1 = header
                    {
                        string gradeName = Cell(ws, row, 1);
                        string subjectName = Cell(ws, row, 2);
                        string testCode = NormalizeTestCode(Cell(ws, row, 3));
                        string question = Cell(ws, row, 4);
                        string optionA = Cell(ws, row, 5);
                        string optionB = Cell(ws, row, 6);
                        string answer = Cell(ws, row, 7);

                        if (gradeName.Length == 0 && subjectName.Length == 0 && question.Length == 0) { continue; }   // blank line

                        string problem = null;
                        if (gradeName.Length == 0 || subjectName.Length == 0 || question.Length == 0) { problem = "grade, subject and question are required"; }
                        else if (testCode == null) { problem = "test must be M1, M2, M3 or FN"; }
                        else if (optionA.Length == 0 || optionB.Length == 0 || answer.Length == 0) { problem = "both options and the correct answer are required"; }

                        if (problem != null)
                        {
                            skipped++;
                            if (firstProblem.Length == 0) { firstProblem = "row " + row + ": " + problem; }
                            continue;
                        }

                        // grade: find by name (case-insensitive) or create
                        FbDoc grade = grades.FirstOrDefault(g => string.Equals(g.Str("name").Trim(), gradeName, StringComparison.OrdinalIgnoreCase));
                        if (grade == null)
                        {
                            Dictionary<string, object> gf = new Dictionary<string, object>();
                            int number = NumberIn(gradeName);
                            gf["name"] = gradeName;
                            gf["image"] = "";
                            gf["order"] = number > 0 ? number : 99;
                            string newId = FirebaseService.Create("grades", null, gf, Token);
                            grade = new FbDoc();
                            grade.Id = newId;
                            grade.Fields = gf;
                            grades.Add(grade);
                        }

                        // subject: match its name or its short code ("Bio" matches the "bio" code), or create
                        List<FbDoc> subjects;
                        if (!subjectsByGrade.TryGetValue(grade.Id, out subjects))
                        {
                            subjects = new List<FbDoc>();
                            subjectsByGrade[grade.Id] = subjects;
                        }
                        FbDoc subject = subjects.FirstOrDefault(s =>
                            string.Equals(s.Str("name").Trim(), subjectName, StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(s.Str("code").Trim(), subjectName, StringComparison.OrdinalIgnoreCase));
                        if (subject == null)
                        {
                            Dictionary<string, object> sf = new Dictionary<string, object>();
                            sf["gradeId"] = grade.Id;
                            sf["name"] = subjectName;
                            sf["image"] = "";
                            sf["order"] = subjects.Count + 1;
                            string newId = FirebaseService.Create("subjects", null, sf, Token);
                            subject = new FbDoc();
                            subject.Id = newId;
                            subject.Fields = sf;
                            subjects.Add(subject);
                        }

                        Dictionary<string, object> q = new Dictionary<string, object>();
                        q["gradeId"] = grade.Id;
                        q["subjectId"] = subject.Id;
                        q["subject"] = subject.Str("name");
                        q["testCode"] = testCode;
                        q["questionText"] = question;
                        q["optionA"] = optionA;
                        q["optionB"] = optionB;
                        q["correctAnswer"] = answer;
                        q["image"] = "";
                        questionIds.Add(Guid.NewGuid().ToString("N"));
                        questionDocs.Add(q);
                    }
                }

                if (questionDocs.Count > 0) { FirebaseService.SetMany("questions", questionIds, questionDocs, Token); }

                lblMsg.ForeColor = System.Drawing.Color.Green;
                lblMsg.Text = HttpUtility.HtmlEncode("Excel import finished. Inserted: " + questionDocs.Count + ", Skipped: " + skipped + "."
                    + (firstProblem.Length > 0 ? " First problem - " + firstProblem + "." : ""));

                RefreshGradeDependentLists();
                BindGrades();
            }
            catch (FirebaseException ex)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = HttpUtility.HtmlEncode("Excel import stopped: " + ex.Message);
            }
            catch (Exception ex)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = HttpUtility.HtmlEncode("Excel import failed: " + ex.Message);
            }
            finally
            {
                try { if (File.Exists(filePath)) { File.Delete(filePath); } } catch (IOException) { }
            }
        }

        // =====================================================================
        // View / edit / delete questions
        // =====================================================================

        private void LoadViewGradeList()
        {
            FillList(ddlGradeView, AllGrades(), "name", "--Select Grade--");
            ddlSubjectView.Items.Clear();
            ddlSubjectView.Items.Add(new ListItem("--Select Subject--", "0"));
        }

        protected void ddlGradeView_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfActiveSection.Value = "quiz-view";
            Run(delegate
            {
                if (HasChoice(ddlGradeView.SelectedValue))
                {
                    FillList(ddlSubjectView, SubjectsOfGrade(ddlGradeView.SelectedValue), "name", "--Select Subject--");
                }
                else
                {
                    ddlSubjectView.Items.Clear();
                    ddlSubjectView.Items.Add(new ListItem("--Select Subject--", "0"));
                }
                gvQuestions.EditIndex = -1;
                LoadQuestions();
            });
        }

        protected void ddlSubjectView_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfActiveSection.Value = "quiz-view";
            Run(delegate
            {
                gvQuestions.EditIndex = -1;
                LoadQuestions();      // show the selected test straight away
            });
        }

        protected void ddlTestView_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfActiveSection.Value = "quiz-view";
            Run(delegate
            {
                gvQuestions.EditIndex = -1;
                LoadQuestions();
            });
        }

        private void LoadQuestions()
        {
            string subjectId = ddlSubjectView.SelectedValue;
            if (!HasChoice(subjectId))
            {
                gvQuestions.DataSource = null;
                gvQuestions.DataBind();
                return;
            }

            Dictionary<string, object> where = new Dictionary<string, object>();
            where["subjectId"] = subjectId;
            where["testCode"] = ddlTestView.SelectedValue;

            List<FbDoc> list = FirebaseService.Query("questions", where, Token)
                .OrderBy(q => q.Str("questionText"), StringComparer.CurrentCulture)
                .ToList();

            gvQuestions.DataSource = PageHelpers.ToTable(list,
                new string[] { "QuestionText", "OptionA", "OptionB", "CorrectAnswer" },
                new string[] { "questionText", "optionA", "optionB", "correctAnswer" });
            gvQuestions.DataBind();
        }

        protected void gvQuestions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            hfActiveSection.Value = "quiz-view";
            gvQuestions.EditIndex = e.NewEditIndex;
            Run(LoadQuestions);
        }

        protected void gvQuestions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            hfActiveSection.Value = "quiz-view";
            gvQuestions.EditIndex = -1;
            Run(LoadQuestions);
        }

        protected void gvQuestions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            hfActiveSection.Value = "quiz-view";
            string questionId = Convert.ToString(gvQuestions.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvQuestions.Rows[e.RowIndex];

            Dictionary<string, object> f = new Dictionary<string, object>();
            f["questionText"] = ((TextBox)row.Cells[0].Controls[0]).Text.Trim();
            f["optionA"] = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            f["optionB"] = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            f["correctAnswer"] = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

            Run(delegate
            {
                FirebaseService.Update("questions", questionId, f, Token);
                gvQuestions.EditIndex = -1;
                LoadQuestions();
            });
        }

        protected void gvQuestions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            hfActiveSection.Value = "quiz-view";
            string questionId = Convert.ToString(gvQuestions.DataKeys[e.RowIndex].Value);
            Run(delegate
            {
                FirebaseService.Delete("questions", questionId, Token);
                LoadQuestions();
                LoadDashboardCounts();
            });
        }

        // =====================================================================
        // Grades
        // =====================================================================

        private void BindGrades()
        {
            gvGrades.DataSource = PageHelpers.ToTable(AllGrades(), new string[] { "Grade" }, new string[] { "name" });
            gvGrades.DataBind();
        }

        protected void gvGrades_RowEditing(object sender, GridViewEditEventArgs e)
        {
            hfActiveSection.Value = "grade-view";
            gvGrades.EditIndex = e.NewEditIndex;
            Run(BindGrades);
        }

        protected void gvGrades_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            hfActiveSection.Value = "grade-view";
            gvGrades.EditIndex = -1;
            Run(BindGrades);
        }

        protected void gvGrades_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            hfActiveSection.Value = "grade-view";
            string id = Convert.ToString(gvGrades.DataKeys[e.RowIndex].Value);
            string gradeName = ((TextBox)gvGrades.Rows[e.RowIndex].Cells[0].Controls[0]).Text.Trim();

            Run(delegate
            {
                if (gradeName.Length == 0)
                {
                    PageHelpers.Alert(this, "The grade name cannot be empty.");
                    return;
                }
                Dictionary<string, object> f = new Dictionary<string, object>();
                f["name"] = gradeName;
                FirebaseService.Update("grades", id, f, Token);
                gvGrades.EditIndex = -1;
                BindGrades();
                RefreshGradeDependentLists();
            });
        }

        protected void gvGrades_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            hfActiveSection.Value = "grade-view";
            string id = Convert.ToString(gvGrades.DataKeys[e.RowIndex].Value);

            Run(delegate
            {
                // a grade takes its subjects and questions with it (SQL used to refuse because of foreign keys)
                foreach (FbDoc s in SubjectsOfGrade(id)) { DeleteSubjectCascade(s.Id); }
                FirebaseService.Delete("grades", id, Token);
                BindGrades();
                RefreshGradeDependentLists();
            });
        }

        // =====================================================================
        // Subjects
        // =====================================================================

        private void BindGradesForSubjects()
        {
            FillList(ddlSubjectViewGrade, AllGrades(), "name", "Select Grade");
        }

        private void BindSubjectsGrid()
        {
            string gradeId = ddlSubjectViewGrade.SelectedValue;
            if (!HasChoice(gradeId))
            {
                gvSubjects.DataSource = null;
                gvSubjects.DataBind();
                return;
            }
            gvSubjects.DataSource = PageHelpers.ToTable(SubjectsOfGrade(gradeId), new string[] { "Subject" }, new string[] { "name" });
            gvSubjects.DataBind();
        }

        protected void ddlSubjectViewGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfActiveSection.Value = "subject-view";
            gvSubjects.EditIndex = -1;
            Run(BindSubjectsGrid);
        }

        protected void btnAddNewSubject_Click(object sender, EventArgs e)
        {
            hfActiveSection.Value = "subject-view";
            string subjectName = txtNewSubject.Text.Trim();
            string gradeId = ddlSubjectViewGrade.SelectedValue;

            if (subjectName.Length == 0 || !HasChoice(gradeId))
            {
                PageHelpers.Alert(this, "Please enter subject and select grade.");
                return;
            }

            Run(delegate
            {
                List<FbDoc> existing = SubjectsOfGrade(gradeId);
                if (existing.Any(s => string.Equals(s.Str("name").Trim(), subjectName, StringComparison.OrdinalIgnoreCase)))
                {
                    PageHelpers.Alert(this, "This grade already has that subject.");
                    return;
                }

                Dictionary<string, object> f = new Dictionary<string, object>();
                f["gradeId"] = gradeId;
                f["name"] = subjectName;
                f["image"] = "";
                f["order"] = existing.Count + 1;
                FirebaseService.Create("subjects", null, f, Token);

                txtNewSubject.Text = "";
                BindSubjectsGrid();
                LoadDashboardCounts();
            });
        }

        protected void gvSubjects_RowEditing(object sender, GridViewEditEventArgs e)
        {
            hfActiveSection.Value = "subject-view";
            gvSubjects.EditIndex = e.NewEditIndex;
            Run(BindSubjectsGrid);
        }

        protected void gvSubjects_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            hfActiveSection.Value = "subject-view";
            gvSubjects.EditIndex = -1;
            Run(BindSubjectsGrid);
        }

        protected void gvSubjects_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            hfActiveSection.Value = "subject-view";
            string subjectId = Convert.ToString(gvSubjects.DataKeys[e.RowIndex].Value);
            string subjectName = ((TextBox)gvSubjects.Rows[e.RowIndex].Cells[0].Controls[0]).Text.Trim();

            Run(delegate
            {
                if (subjectName.Length == 0)
                {
                    PageHelpers.Alert(this, "The subject name cannot be empty.");
                    return;
                }

                Dictionary<string, object> f = new Dictionary<string, object>();
                f["name"] = subjectName;
                FirebaseService.Update("subjects", subjectId, f, Token);

                // Quizzes find their questions by subject name, so renamed subjects must carry their questions along.
                foreach (FbDoc q in FirebaseService.Query("questions", "subjectId", subjectId, Token))
                {
                    Dictionary<string, object> qf = new Dictionary<string, object>();
                    qf["subject"] = subjectName;
                    FirebaseService.Update("questions", q.Id, qf, Token);
                }

                gvSubjects.EditIndex = -1;
                BindSubjectsGrid();
            });
        }

        protected void gvSubjects_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            hfActiveSection.Value = "subject-view";
            string subjectId = Convert.ToString(gvSubjects.DataKeys[e.RowIndex].Value);

            Run(delegate
            {
                DeleteSubjectCascade(subjectId);
                BindSubjectsGrid();
                LoadDashboardCounts();
            });
        }
    }
}
