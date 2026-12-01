using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EDUBox
{
    public partial class Quiz : System.Web.UI.Page
    {
        private const int QuestionsPerQuiz = 5;
        private const string SessionKey = "Quiz.Questions";

        private List<Question> questions
        {
            get { return Session[SessionKey] as List<Question>; }
            set { Session[SessionKey] = value; }
        }

        private int QIndex
        {
            get { return (int)(ViewState["QIndex"] ?? 0); }
            set { ViewState["QIndex"] = value; }
        }

        // Kept in ViewState (not Session) so it can no longer clash with the "Score" of the map game.
        private int Score
        {
            get { return (int)(ViewState["Score"] ?? 0); }
            set { ViewState["Score"] = value; }
        }

        private bool Answered
        {
            get { return (bool)(ViewState["Answered"] ?? false); }
            set { ViewState["Answered"] = value; }
        }

        private string Text(string key)
        {
            return (string)ViewState[key] ?? "";
        }

        /// <summary>Where the round back arrow goes: the subject list of the current grade.</summary>
        protected string BackUrl
        {
            get
            {
                string grade = Request.QueryString["GradeId"];
                if (PageHelpers.IsSafeId(grade)) { return "Subject.aspx?GradeId=" + Server.UrlEncode(grade); }
                return "index.aspx";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string grade = Request.QueryString["GradeId"];
                string subject = Request.QueryString["Subject"];
                string test = Request.QueryString["ExamPeriod"];

                if (PageHelpers.IsSafeId(grade) && !string.IsNullOrWhiteSpace(subject) && PageHelpers.IsSafeId(test))
                {
                    ViewState["GradeId"] = grade;
                    ViewState["SubjectName"] = subject;
                    ViewState["TestCode"] = test;
                    LoadQuestions(grade, subject, test);
                }
                else
                {
                    ShowOnlyMessage("\u274C Missing Grade, Subject, or Test parameters!");
                }
            }
            else if (questions == null)
            {
                // The session expired (or the server restarted) - the quiz cannot continue.
                Response.Redirect("index.aspx");
            }
        }

        private void LoadQuestions(string gradeId, string subject, string examPeriod)
        {
            List<Question> loaded = new List<Question>();
            try
            {
                Dictionary<string, object> where = new Dictionary<string, object>();
                where["gradeId"] = gradeId;
                where["subject"] = subject;
                where["testCode"] = examPeriod;

                List<FbDoc> docs = FirebaseService.Query("questions", where, null);
                PageHelpers.Shuffle(docs);                       // random questions every time
                foreach (FbDoc d in docs.Take(QuestionsPerQuiz))
                {
                    loaded.Add(new Question
                    {
                        QuestionText = d.Str("questionText"),
                        OptionA = d.Str("optionA"),
                        OptionB = d.Str("optionB"),
                        CorrectAnswer = d.Str("correctAnswer"),
                        ImageUrl = d.Str("image"),
                        ImageCredit = d.Str("imageCredit")
                    });
                }
            }
            catch (FirebaseException ex)
            {
                ShowOnlyMessage("\u26A0 Cannot load the questions right now. " + HttpUtility.HtmlEncode(ex.Message));
                return;
            }

            if (loaded.Count == 0)
            {
                ShowOnlyMessage("\U0001F615 No questions found for this quiz!");
                return;
            }

            questions = loaded;
            QIndex = 0;
            Score = 0;
            Answered = false;
            ShowQuestion();
        }

        /// <summary>Error / empty states: hide the quiz widgets and offer a way back.</summary>
        private void ShowOnlyMessage(string html)
        {
            litQuestionText.Text = html;
            btnA.Visible = btnB.Visible = btnC.Visible = false;
            nextBtn.Visible = false;
            quizImg.Visible = false;
            litImgCredit.Visible = false;
            lblQuestionNumber.Visible = false;
            stepsContainer.Visible = false;
            timerDisplay.Visible = false;
            homeBtn.Text = "Back to Home";
            homeBtn.Visible = true;
        }

        private void RenderSteps()
        {
            if (questions == null || questions.Count == 0) return;

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            int totalQuestions = questions.Count;

            for (int i = 0; i < totalQuestions; i++)
            {
                string cssClass = "circle";
                if (i < QIndex) { cssClass += " completed"; }
                else if (i == QIndex) { cssClass += " active"; }

                sb.Append("<div class='").Append(cssClass).Append("'>").Append(i + 1).Append("</div>");

                if (i < totalQuestions - 1) { sb.Append("<div class='line'></div>"); }
            }

            phSteps.Controls.Clear();
            phSteps.Controls.Add(new LiteralControl(sb.ToString()));
        }

        private void ShowQuestion()
        {
            btnA.Enabled = btnB.Enabled = btnC.Enabled = true;
            btnA.CssClass = btnB.CssClass = btnC.CssClass = "choice-btn";
            feedback.Text = "";
            Answered = false;

            Question q = questions[QIndex];

            List<string> options = new List<string> { q.OptionA, q.OptionB, q.CorrectAnswer };
            PageHelpers.Shuffle(options);

            litQuestionText.Text = HttpUtility.HtmlEncode(q.QuestionText);
            quizImg.ImageUrl = q.ImageUrl;
            quizImg.Visible = !string.IsNullOrEmpty(q.ImageUrl);
            litImgCredit.Visible = quizImg.Visible && !string.IsNullOrEmpty(q.ImageCredit);
            litImgCredit.Text = "<div style=\"font-size:11px;color:#666;margin-top:4px;\">Image: " + HttpUtility.HtmlEncode(q.ImageCredit) + "</div>";

            btnA.Text = options[0];
            btnB.Text = options[1];
            btnC.Text = options[2];

            lblQuestionNumber.Text = "Question: " + (QIndex + 1) + "/" + questions.Count;

            // "Next" only appears after the question was answered (or time ran out),
            // otherwise a student could skip every question.
            nextBtn.Visible = false;
            RenderSteps();
        }

        private static bool SameText(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.Ordinal);
        }

        private void LockChoices(Question q)
        {
            Button[] all = new Button[] { btnA, btnB, btnC };
            foreach (Button b in all)
            {
                b.Enabled = false;
                b.CssClass = "choice-btn";
            }
            // highlight the right answer (only one button, even if two choices have identical text)
            foreach (Button b in all)
            {
                if (SameText(b.Text, q.CorrectAnswer)) { b.CssClass += " correct"; break; }
            }
        }

        protected void Answer_Click(object sender, EventArgs e)
        {
            if (questions == null || QIndex >= questions.Count || Answered) return;

            Button clicked = sender as Button;
            if (clicked == null) return;

            Question q = questions[QIndex];
            Answered = true;
            LockChoices(q);

            if (SameText(clicked.Text, q.CorrectAnswer))
            {
                Score++;
                clicked.CssClass = "choice-btn correct";
                feedback.Text = "\u2705 Correct!";
                feedback.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                clicked.CssClass += " wrong";
                feedback.Text = "\u274C Wrong! Correct answer: " + HttpUtility.HtmlEncode(q.CorrectAnswer);
                feedback.ForeColor = System.Drawing.Color.Red;
            }
            nextBtn.Visible = true;
            RenderSteps();
        }

        protected void Timeout_Click(object sender, EventArgs e)
        {
            if (questions == null || QIndex >= questions.Count || Answered) return;

            Question q = questions[QIndex];
            Answered = true;
            LockChoices(q);

            // every other choice counts as wrong
            Button[] all = new Button[] { btnA, btnB, btnC };
            foreach (Button b in all)
            {
                if (!b.CssClass.Contains("correct")) { b.CssClass += " wrong"; }
            }

            feedback.Text = "\u23F0 Time's up! Correct answer: " + HttpUtility.HtmlEncode(q.CorrectAnswer);
            feedback.ForeColor = System.Drawing.Color.OrangeRed;

            nextBtn.Visible = true;
            RenderSteps();
        }

        private string CalculateUserGrade(double percentage)
        {
            if (percentage >= 90) { return "A+ (Excellent!) <br/> လက်ဆောင်ရရှိပါသည်။"; }
            if (percentage >= 80) { return "A (Great job!) <br/> လက်ဆောင်ရရှိပါသည်။"; }
            if (percentage >= 70) { return "B (Good effort) "; }
            if (percentage >= 60) { return "C (Pass)"; }
            return "F (Needs improvement)";
        }

        protected void next_Click(object sender, EventArgs e)
        {
            // Ignore a Next click that arrives before the question was answered.
            if (questions == null || !Answered) return;

            QIndex++;

            if (QIndex >= questions.Count)
            {
                double percentage = (double)Score / questions.Count * 100;
                string userGrade = CalculateUserGrade(percentage);
                string subjectName = Text("SubjectName");
                if (subjectName.Length == 0) subjectName = "Quiz";

                SaveResult(percentage);

                // The subject name comes from the URL, so it MUST be HTML-encoded before it is shown.
                feedback.Text = "\U0001F3AF " + HttpUtility.HtmlEncode(subjectName) + " Quiz Completed!<br/><br/>" +
                                "Final Score: " + Score + " / " + questions.Count + " ( " + percentage.ToString("F0") + " % )" + "<br/><br/>" +
                                "Your Performance Grade: " + userGrade;
                feedback.ForeColor = System.Drawing.Color.Black;

                homeBtn.Text = subjectName + "ဘာသာရပ်သို့ပြန်သွားမည်။";

                btnA.Visible = btnB.Visible = btnC.Visible = false;
                nextBtn.Visible = false;
                quizImg.Visible = false;
                litImgCredit.Visible = false;
                lblQuestionNumber.Visible = false;
                stepsContainer.Visible = false;
                timerDisplay.Visible = false;
                litQuestionText.Visible = false;
                homeBtn.Visible = true;
                return;
            }

            ShowQuestion();
        }

        protected void homeBtn_Click(object sender, EventArgs e)
        {
            string grade = Text("GradeId");
            if (PageHelpers.IsSafeId(grade))
            {
                Response.Redirect("Subject.aspx?GradeId=" + Server.UrlEncode(grade));
            }
            else
            {
                Response.Redirect("index.aspx");
            }
        }

        /// <summary>Store the finished quiz in Firestore (collection "results"). Never breaks the quiz if it fails.</summary>
        private void SaveResult(double percentage)
        {
            if (ViewState["ResultSaved"] != null) return;
            ViewState["ResultSaved"] = true;
            try
            {
                Dictionary<string, object> f = new Dictionary<string, object>();
                f["gradeId"] = Text("GradeId");
                f["subject"] = Text("SubjectName");
                f["testCode"] = Text("TestCode");
                f["score"] = Score;
                f["total"] = questions.Count;
                f["percent"] = (int)Math.Round(percentage);
                f["createdAt"] = DateTime.UtcNow;
                FirebaseService.Create("results", null, f, null);
            }
            catch (Exception)
            {
                // result history is optional
            }
        }

        [Serializable]
        public class Question
        {
            public string QuestionText { get; set; }
            public string OptionA { get; set; }
            public string OptionB { get; set; }
            public string CorrectAnswer { get; set; }
            public string ImageUrl { get; set; }
            public string ImageCredit { get; set; }
        }
    }
}
