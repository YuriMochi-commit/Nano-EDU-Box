using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EDUBox
{
    /// <summary>
    /// Admin only. The AI makes suggestions (aiDrafts); nothing reaches students until the admin approves it.
    ///   image  draft -> questions/{id}.image
    ///   typing draft -> typingParagraphs
    ///   news   draft -> eduNews (shown on EduNews.aspx)
    /// </summary>
    public partial class AdminAI : System.Web.UI.Page
    {
        private string Token
        {
            get { return FirebaseService.AdminToken(Session); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Token == null)
            {
                Response.Redirect("LoginForm.aspx");
                return;
            }

            if (!IsPostBack)
            {
                pnlNoKey.Visible = !AiService.IsConfigured;
                Run(delegate
                {
                    LoadGrades();
                    BindAll();
                });
            }
        }

        // ------------------------------------------------------------------
        // helpers
        // ------------------------------------------------------------------

        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (FirebaseException ex)
            {
                Msg(ex.Message, false);
            }
            catch (AiException ex)
            {
                Msg(ex.Message, false);
            }
        }

        private void Msg(string text, bool ok)
        {
            lblMsg.Text = HttpUtility.HtmlEncode(text);
            lblMsg.CssClass = ok ? "msg ok" : "msg err";
            lblMsg.Visible = true;
        }

        private static int ParseInt(string s, int fallback)
        {
            int n;
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out n) ? n : fallback;
        }

        private void LoadGrades()
        {
            ddlImgGrade.Items.Clear();
            foreach (FbDoc g in FirebaseService.GetAll("grades").OrderBy(x => x.Int("order")))
            {
                ddlImgGrade.Items.Add(new ListItem(g.Str("name"), g.Id));
            }
        }

        private void BindAll()
        {
            List<FbDoc> drafts = FirebaseService.GetAll("aiDrafts", Token)
                .OrderBy(d => d.Str("createdAt"))
                .ToList();

            // --- picture suggestions
            DataTable img = new DataTable();
            foreach (string c in new string[] { "Id", "thumb", "page", "question", "keyword", "credit" }) { img.Columns.Add(c, typeof(string)); }
            foreach (FbDoc d in drafts.Where(x => x.Str("kind") == "image"))
            {
                img.Rows.Add(d.Id, d.Str("imageUrl"), d.Str("pageUrl"), d.Str("question"), d.Str("keyword"), d.Str("credit"));
            }
            rptImages.DataSource = img;
            rptImages.DataBind();
            lblImgNone.Visible = img.Rows.Count == 0;

            // --- typing paragraphs
            DataTable typ = new DataTable();
            foreach (string c in new string[] { "Id", "lang", "text" }) { typ.Columns.Add(c, typeof(string)); }
            foreach (FbDoc d in drafts.Where(x => x.Str("kind") == "typing"))
            {
                typ.Rows.Add(d.Id, d.Str("lang") == "my" ? "Myanmar" : "English", d.Str("text"));
            }
            rptTyping.DataSource = typ;
            rptTyping.DataBind();
            lblTypNone.Visible = typ.Rows.Count == 0;

            // --- news drafts
            DataTable news = new DataTable();
            foreach (string c in new string[] { "Id", "title", "topic", "summary", "sourcesHtml" }) { news.Columns.Add(c, typeof(string)); }
            foreach (FbDoc d in drafts.Where(x => x.Str("kind") == "news"))
            {
                news.Rows.Add(d.Id, d.Str("title"), d.Str("topic"), d.Str("summary"), PageHelpers.SourcesHtml(d.Str("sources")));
            }
            rptNews.DataSource = news;
            rptNews.DataBind();
            lblNewsNone.Visible = news.Rows.Count == 0;

            // --- already published
            DataTable pub = new DataTable();
            foreach (string c in new string[] { "Id", "title", "topic", "date" }) { pub.Columns.Add(c, typeof(string)); }
            foreach (FbDoc d in FirebaseService.GetAll("eduNews").OrderByDescending(x => x.Str("createdAt")))
            {
                string when = d.Str("createdAt");
                if (when.Length >= 10) { when = when.Substring(0, 10); }
                pub.Rows.Add(d.Id, d.Str("title"), d.Str("topic"), when);
            }
            rptPublished.DataSource = pub;
            rptPublished.DataBind();
            lblPubNone.Visible = pub.Rows.Count == 0;
        }

        private Dictionary<string, object> NewDraft(string kind)
        {
            Dictionary<string, object> f = new Dictionary<string, object>();
            f["kind"] = kind;
            f["createdAt"] = DateTime.UtcNow;
            return f;
        }

        // ------------------------------------------------------------------
        // 1) pictures
        // ------------------------------------------------------------------

        protected void btnFindImages_Click(object sender, EventArgs e)
        {
            Server.ScriptTimeout = 300;
            Run(delegate
            {
                string gradeId = ddlImgGrade.SelectedValue;
                if (!PageHelpers.IsSafeId(gradeId)) { Msg("Choose a grade first.", false); return; }
                int limit = ParseInt(ddlImgLimit.SelectedValue, 5);

                // questions that already have a waiting suggestion are skipped
                HashSet<string> waiting = new HashSet<string>();
                foreach (FbDoc d in FirebaseService.Query("aiDrafts", "kind", "image", Token))
                {
                    waiting.Add(d.Str("questionId"));
                }

                int tried = 0, created = 0, noPicture = 0;
                string stopReason = "";

                foreach (FbDoc q in FirebaseService.Query("questions", "gradeId", gradeId, Token))
                {
                    if (tried >= limit) { break; }
                    if (q.Str("image").Length > 0) { continue; }
                    if (q.Fields.ContainsKey("aiImageChecked")) { continue; }
                    if (waiting.Contains(q.Id)) { continue; }
                    tried++;

                    try
                    {
                        bool skip;
                        string keyword = AiService.ImageKeyword(q.Str("subject"), q.Str("questionText"), q.Str("optionA"), q.Str("optionB"), out skip);
                        List<ImageCandidate> found = skip ? new List<ImageCandidate>() : AiService.FindImages(keyword, 3);

                        if (found.Count == 0)
                        {
                            // remember it, so the next run does not try this question again
                            Dictionary<string, object> mark = new Dictionary<string, object>();
                            mark["aiImageChecked"] = true;
                            FirebaseService.Update("questions", q.Id, mark, Token);
                            noPicture++;
                            continue;
                        }

                        foreach (ImageCandidate c in found)
                        {
                            Dictionary<string, object> f = NewDraft("image");
                            f["questionId"] = q.Id;
                            f["question"] = q.Str("questionText");
                            f["keyword"] = keyword;
                            f["imageUrl"] = c.ThumbUrl;
                            f["pageUrl"] = c.PageUrl;
                            f["credit"] = c.Credit;
                            FirebaseService.Create("aiDrafts", null, f, Token);
                        }
                        created++;
                    }
                    catch (AiException ex)
                    {
                        stopReason = ex.Message;   // quota / key / network problem: stop instead of repeating it
                        break;
                    }
                }

                string summary = "Checked " + tried + " question(s): " + created + " with picture suggestions, " + noPicture + " without a suitable picture.";
                if (tried == 0) { summary = "No more questions without a picture in this grade (or all were already checked)."; }
                if (stopReason.Length > 0) { summary += " Stopped early. " + stopReason; }
                Msg(summary, stopReason.Length == 0);
                BindAll();
            });
        }

        protected void rptImages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id = Convert.ToString(e.CommandArgument);
            if (!PageHelpers.IsSafeId(id)) { return; }
            string command = e.CommandName;

            Run(delegate
            {
                if (command == "use")
                {
                    FbDoc d = FirebaseService.Get("aiDrafts", id, Token);
                    string questionId = d == null ? "" : d.Str("questionId");
                    string url = d == null ? "" : d.Str("imageUrl");
                    if (d == null || !PageHelpers.IsSafeId(questionId) || !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    {
                        Msg("This suggestion is not valid any more.", false);
                    }
                    else
                    {
                        Dictionary<string, object> f = new Dictionary<string, object>();
                        f["image"] = url;
                        f["imageCredit"] = d.Str("credit");
                        f["aiImageChecked"] = true;
                        FirebaseService.Update("questions", questionId, f, Token);

                        // the other suggestions for the same question are no longer needed
                        foreach (FbDoc other in FirebaseService.Query("aiDrafts", "questionId", questionId, Token))
                        {
                            FirebaseService.Delete("aiDrafts", other.Id, Token);
                        }
                        Msg("Picture saved. Students will see it with its credit line.", true);
                    }
                }
                else if (command == "reject")
                {
                    FirebaseService.Delete("aiDrafts", id, Token);
                    Msg("Suggestion removed.", true);
                }
                BindAll();
            });
        }

        // ------------------------------------------------------------------
        // 2) typing paragraphs
        // ------------------------------------------------------------------

        protected void btnGenTyping_Click(object sender, EventArgs e)
        {
            Server.ScriptTimeout = 300;
            Run(delegate
            {
                string lang = ddlTypLang.SelectedValue == "my" ? "my" : "en";
                int count = ParseInt(ddlTypCount.SelectedValue, 3);
                List<string> paragraphs = AiService.TypingParagraphs(lang, count, txtTypTopic.Text.Trim());
                foreach (string p in paragraphs)
                {
                    Dictionary<string, object> f = NewDraft("typing");
                    f["lang"] = lang;
                    f["text"] = p;
                    FirebaseService.Create("aiDrafts", null, f, Token);
                }
                Msg(paragraphs.Count + " paragraph(s) written. Please read them below.", true);
                BindAll();
            });
        }

        protected void rptTyping_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id = Convert.ToString(e.CommandArgument);
            if (!PageHelpers.IsSafeId(id)) { return; }
            string command = e.CommandName;

            Run(delegate
            {
                if (command == "approve")
                {
                    FbDoc d = FirebaseService.Get("aiDrafts", id, Token);
                    if (d == null || d.Str("text").Length == 0)
                    {
                        Msg("This paragraph is not valid any more.", false);
                    }
                    else
                    {
                        Dictionary<string, object> f = new Dictionary<string, object>();
                        f["lang"] = d.Str("lang") == "my" ? "my" : "en";
                        f["text"] = d.Str("text");
                        FirebaseService.Create("typingParagraphs", null, f, Token);
                        FirebaseService.Delete("aiDrafts", id, Token);
                        Msg("Paragraph added to the typing pages.", true);
                    }
                }
                else if (command == "reject")
                {
                    FirebaseService.Delete("aiDrafts", id, Token);
                    Msg("Paragraph removed.", true);
                }
                BindAll();
            });
        }

        // ------------------------------------------------------------------
        // 3) education information
        // ------------------------------------------------------------------

        protected void btnGenNews_Click(object sender, EventArgs e)
        {
            Server.ScriptTimeout = 300;
            Run(delegate
            {
                string lang = ddlNewsLang.SelectedValue == "en" ? "en" : "my";
                int count = ParseInt(ddlNewsCount.SelectedValue, 3);
                NewsResult result = AiService.EducationNews(lang, count, txtNewsFocus.Text.Trim());

                string sources = string.Join("\n", result.Sources
                    .Select(s => s.Key.Replace('\t', ' ').Replace('\n', ' ') + "\t" + s.Value)
                    .ToArray());

                foreach (NewsItem item in result.Items)
                {
                    Dictionary<string, object> f = NewDraft("news");
                    f["lang"] = lang;
                    f["title"] = item.Title;
                    f["topic"] = item.Topic;
                    f["summary"] = item.Summary;
                    f["sources"] = sources;
                    FirebaseService.Create("aiDrafts", null, f, Token);
                }
                Msg(result.Items.Count + " item(s) found. Please check them below before publishing.", true);
                BindAll();
            });
        }

        protected void rptNews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id = Convert.ToString(e.CommandArgument);
            if (!PageHelpers.IsSafeId(id)) { return; }
            string command = e.CommandName;

            Run(delegate
            {
                if (command == "publish")
                {
                    FbDoc d = FirebaseService.Get("aiDrafts", id, Token);
                    if (d == null || d.Str("title").Length == 0)
                    {
                        Msg("This item is not valid any more.", false);
                    }
                    else
                    {
                        Dictionary<string, object> f = new Dictionary<string, object>();
                        f["lang"] = d.Str("lang");
                        f["title"] = d.Str("title");
                        f["topic"] = d.Str("topic");
                        f["summary"] = d.Str("summary");
                        f["sources"] = d.Str("sources");
                        f["createdAt"] = DateTime.UtcNow;
                        FirebaseService.Create("eduNews", null, f, Token);
                        FirebaseService.Delete("aiDrafts", id, Token);
                        Msg("Published. It is now on the Education News page.", true);
                    }
                }
                else if (command == "reject")
                {
                    FirebaseService.Delete("aiDrafts", id, Token);
                    Msg("Item removed.", true);
                }
                BindAll();
            });
        }

        protected void rptPublished_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id = Convert.ToString(e.CommandArgument);
            if (!PageHelpers.IsSafeId(id)) { return; }
            string command = e.CommandName;

            Run(delegate
            {
                if (command == "delete")
                {
                    FirebaseService.Delete("eduNews", id, Token);
                    Msg("Removed from the Education News page.", true);
                }
                BindAll();
            });
        }
    }
}
