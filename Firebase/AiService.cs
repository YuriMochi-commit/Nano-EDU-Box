using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace EDUBox
{
    public class AiException : Exception
    {
        public AiException(string message) : base(message) { }
    }

    /// <summary>One picture found on Wikimedia Commons.</summary>
    public class ImageCandidate
    {
        public string Title;
        public string ThumbUrl;
        public string PageUrl;
        public string License;
        public string Credit;
    }

    public class NewsItem
    {
        public string Title;
        public string Topic;
        public string Summary;
    }

    public class NewsResult
    {
        public List<NewsItem> Items = new List<NewsItem>();
        /// <summary>Web pages Google Search used (title, url).</summary>
        public List<KeyValuePair<string, string>> Sources = new List<KeyValuePair<string, string>>();
    }

    /// <summary>
    /// Gemini (text + Google Search grounding) and Wikimedia Commons (pictures) over plain REST.
    /// Everything here is called from the ADMIN pages only; the Gemini key stays on the server.
    /// </summary>
    public static class AiService
    {
        static AiService()
        {
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        }

        // ------------------------------------------------------------------
        // Settings
        // ------------------------------------------------------------------

        public static bool IsConfigured
        {
            get
            {
                string k = ConfigurationManager.AppSettings["Gemini.ApiKey"];
                return !string.IsNullOrWhiteSpace(k) && !k.StartsWith("YOUR_", StringComparison.Ordinal);
            }
        }

        private static string ApiKey
        {
            get
            {
                if (!IsConfigured)
                {
                    throw new AiException("Gemini API key is not set. Put it in secrets.config (see FIREBASE_SETUP.md, part 8).");
                }
                return ConfigurationManager.AppSettings["Gemini.ApiKey"].Trim();
            }
        }

        public static string ModelName
        {
            get { return Model; }
        }

        /// <summary>Tiny request used by the "Test AI connection" button.</summary>
        public static string TestGemini()
        {
            string t = Generate("Reply with the single word OK.", false, false, 0.0, null, 40000);
            return t.Length > 60 ? t.Substring(0, 60) : t;
        }

        /// <summary>
        /// Names of the "flash" models this key may use (quick request, used by the test button to
        /// show whether Google can be reached and which model names are valid).
        /// </summary>
        public static List<string> ListFlashModels()
        {
            string resp = Http("GET", "https://generativelanguage.googleapis.com/v1beta/models?pageSize=200", null, ApiKey, 20000);
            Dictionary<string, object> root = AsDict(Json().DeserializeObject(resp));
            List<string> names = new List<string>();
            foreach (object m in AsList(Get(root, "models")))
            {
                Dictionary<string, object> d = AsDict(m);
                string name = Convert.ToString(Get(d, "name"), CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(name) || name.IndexOf("flash", StringComparison.OrdinalIgnoreCase) < 0) { continue; }
                string lower = name.ToLowerInvariant();
                if (lower.Contains("tts") || lower.Contains("audio") || lower.Contains("image") || lower.Contains("live")
                    || lower.Contains("native") || lower.Contains("robotics") || lower.Contains("computer") || lower.Contains("embed")) { continue; }
                bool canGenerate = false;
                foreach (object method in AsList(Get(d, "supportedGenerationMethods")))
                {
                    if (Convert.ToString(method, CultureInfo.InvariantCulture) == "generateContent") { canGenerate = true; }
                }
                if (!canGenerate) { continue; }
                if (name.StartsWith("models/", StringComparison.Ordinal)) { name = name.Substring(7); }
                names.Add(name);
            }
            return names;
        }

        private static string _workingModel;

        private static string Model
        {
            get
            {
                if (!string.IsNullOrEmpty(_workingModel)) { return _workingModel; }
                string m = ConfigurationManager.AppSettings["Gemini.Model"];
                return string.IsNullOrWhiteSpace(m) ? "gemini-flash-latest" : m.Trim();
            }
        }

        private static string PostModel(string model, string json, int timeoutMs)
        {
            string url = "https://generativelanguage.googleapis.com/v1beta/models/" + Uri.EscapeDataString(model) + ":generateContent";
            return Http("POST", url, json, ApiKey, timeoutMs);
        }

        /// <summary>
        /// Calls the configured model. If Google says the model is retired / not found / not allowed for
        /// this key, asks Google which models the key can use and tries them (newest-looking first).
        /// The first one that works is remembered until the app restarts.
        /// </summary>
        private static string PostWithFallback(string json, int timeoutMs)
        {
            string first = Model;
            try
            {
                // "high demand" spikes are temporary: retry the same model a couple of times first
                int attempt = 0;
                while (true)
                {
                    try { return PostModel(first, json, timeoutMs); }
                    catch (AiException busy)
                    {
                        bool isBusy = busy.Message.IndexOf("high demand", StringComparison.OrdinalIgnoreCase) >= 0
                            || busy.Message.IndexOf("overloaded", StringComparison.OrdinalIgnoreCase) >= 0
                            || busy.Message.IndexOf("try again later", StringComparison.OrdinalIgnoreCase) >= 0
                            || busy.Message.IndexOf("(503)", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (!isBusy || attempt >= 2) { throw; }
                        attempt++;
                        System.Threading.Thread.Sleep(2000 * attempt);
                    }
                }
            }
            catch (AiException ex)
            {
                string m = ex.Message;
                bool modelProblem = m.IndexOf("timed out", StringComparison.OrdinalIgnoreCase) >= 0
                    || m.IndexOf("high demand", StringComparison.OrdinalIgnoreCase) >= 0
                    || m.IndexOf("overloaded", StringComparison.OrdinalIgnoreCase) >= 0
                    || m.IndexOf("try again later", StringComparison.OrdinalIgnoreCase) >= 0
                    || m.IndexOf("no longer available", StringComparison.OrdinalIgnoreCase) >= 0
                    || m.IndexOf("not found", StringComparison.OrdinalIgnoreCase) >= 0
                    || m.IndexOf("not supported", StringComparison.OrdinalIgnoreCase) >= 0
                    || m.IndexOf("(404)", StringComparison.OrdinalIgnoreCase) >= 0;
                if (!modelProblem) { throw; }

                List<string> names;
                try { names = ListFlashModels(); }
                catch (AiException) { throw ex; }

                // newest-looking first: higher version numbers, "lite" last, previews/experimental last
                names = names
                    .Where(n => !string.Equals(n, first, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(n => n.IndexOf("preview", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("exp", StringComparison.OrdinalIgnoreCase) >= 0 ? 1 : 0)
                    .ThenBy(n => n.IndexOf("lite", StringComparison.OrdinalIgnoreCase) >= 0 ? 1 : 0)
                    .ThenByDescending(n => n, StringComparer.OrdinalIgnoreCase)
                    .Take(4).ToList();

                string lastError = ex.Message;
                foreach (string candidate in names)
                {
                    try
                    {
                        string r = PostModel(candidate, json, Math.Min(timeoutMs, 30000));
                        _workingModel = candidate;
                        return r;
                    }
                    catch (AiException ex2) { lastError = ex2.Message; }
                }
                throw new AiException(lastError + " (also tried: " + (names.Count == 0 ? "no other models listed for this key" : string.Join(", ", names)) + ")");
            }
        }

        // ------------------------------------------------------------------
        // HTTP + JSON plumbing
        // ------------------------------------------------------------------

        private static JavaScriptSerializer Json()
        {
            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = int.MaxValue;
            return ser;
        }

        private static Dictionary<string, object> AsDict(object o)
        {
            return o as Dictionary<string, object>;
        }

        private static List<object> AsList(object o)
        {
            List<object> list = new List<object>();
            if (o == null || o is string) { return list; }
            IEnumerable e = o as IEnumerable;
            if (e == null || o is IDictionary) { return list; }
            foreach (object x in e) { list.Add(x); }
            return list;
        }

        private static object Get(Dictionary<string, object> d, string key)
        {
            object v;
            return (d != null && d.TryGetValue(key, out v)) ? v : null;
        }

        private static string Http(string method, string url, string body, string geminiKey, int timeoutMs)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = method;
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.UserAgent = "NanoEDUBox/1.0 (school learning website; content is reviewed by an admin)";
            req.Accept = "application/json";
            if (geminiKey != null) { req.Headers["x-goog-api-key"] = geminiKey; }

            if (body != null)
            {
                byte[] data = Encoding.UTF8.GetBytes(body);
                req.ContentType = "application/json; charset=utf-8";
                req.ContentLength = data.Length;
                using (Stream s = req.GetRequestStream()) { s.Write(data, 0, data.Length); }
            }

            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader r = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    return r.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                string detail = "";
                if (ex.Response != null)
                {
                    try
                    {
                        using (StreamReader r = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8))
                        {
                            detail = r.ReadToEnd();
                        }
                    }
                    catch (Exception) { }
                }
                throw new AiException(Describe(ex, detail));
            }
        }

        private static string Describe(WebException ex, string detail)
        {
            string msg = ex.Message;
            try
            {
                Dictionary<string, object> root = AsDict(Json().DeserializeObject(detail));
                Dictionary<string, object> err = AsDict(Get(root, "error"));
                string m = Convert.ToString(Get(err, "message"), CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(m)) { msg = m; }
            }
            catch (Exception) { }
            if (msg.Length > 300) { msg = msg.Substring(0, 300) + "..."; }
            return "AI request failed: " + msg;
        }

        // ------------------------------------------------------------------
        // Gemini
        // ------------------------------------------------------------------

        private static string Generate(string prompt, bool jsonOutput, bool useSearch, double temperature,
                                       List<KeyValuePair<string, string>> sources)
        {
            return Generate(prompt, jsonOutput, useSearch, temperature, sources, 90000);
        }

        private static string Generate(string prompt, bool jsonOutput, bool useSearch, double temperature,
                                       List<KeyValuePair<string, string>> sources, int timeoutMs)
        {
            Dictionary<string, object> part = new Dictionary<string, object>();
            part["text"] = prompt;
            Dictionary<string, object> content = new Dictionary<string, object>();
            content["parts"] = new object[] { part };

            Dictionary<string, object> config = new Dictionary<string, object>();
            config["temperature"] = temperature;
            if (jsonOutput) { config["responseMimeType"] = "application/json"; }
            config["responseModalities"] = new object[] { "TEXT" };

            Dictionary<string, object> body = new Dictionary<string, object>();
            body["contents"] = new object[] { content };
            body["generationConfig"] = config;
            if (useSearch)
            {
                Dictionary<string, object> tool = new Dictionary<string, object>();
                tool["google_search"] = new Dictionary<string, object>();
                body["tools"] = new object[] { tool };
            }

            string resp = PostWithFallback(Json().Serialize(body), timeoutMs);

            Dictionary<string, object> root = AsDict(Json().DeserializeObject(resp));
            List<object> candidates = AsList(Get(root, "candidates"));
            if (candidates.Count == 0)
            {
                Dictionary<string, object> fb = AsDict(Get(root, "promptFeedback"));
                string reason = Convert.ToString(Get(fb, "blockReason"), CultureInfo.InvariantCulture);
                throw new AiException("The AI returned no answer" + (string.IsNullOrEmpty(reason) ? "." : " (blocked: " + reason + ")."));
            }

            Dictionary<string, object> cand = AsDict(candidates[0]);
            StringBuilder text = new StringBuilder();
            Dictionary<string, object> cc = AsDict(Get(cand, "content"));
            foreach (object p in AsList(Get(cc, "parts")))
            {
                Dictionary<string, object> pd = AsDict(p);
                object thought = Get(pd, "thought");
                if (thought is bool && (bool)thought) { continue; }
                string t = Convert.ToString(Get(pd, "text"), CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(t)) { text.Append(t); }
            }

            if (sources != null)
            {
                Dictionary<string, object> gm = AsDict(Get(cand, "groundingMetadata"));
                foreach (object chunk in AsList(Get(gm, "groundingChunks")))
                {
                    Dictionary<string, object> web = AsDict(Get(AsDict(chunk), "web"));
                    string uri = Convert.ToString(Get(web, "uri"), CultureInfo.InvariantCulture);
                    string title = Convert.ToString(Get(web, "title"), CultureInfo.InvariantCulture);
                    if (string.IsNullOrEmpty(uri)) { continue; }
                    if (sources.Any(s => s.Value == uri)) { continue; }
                    sources.Add(new KeyValuePair<string, string>(string.IsNullOrEmpty(title) ? uri : title, uri));
                }
            }

            string result = text.ToString().Trim();
            if (result.Length == 0)
            {
                string fr = Convert.ToString(Get(cand, "finishReason"), CultureInfo.InvariantCulture);
                string raw = resp.Length > 400 ? resp.Substring(0, 400) : resp;
                throw new AiException("The AI answered with empty text (finishReason: " + fr + "). Raw: " + raw);
            }
            return result;
        }

        private static string StripFences(string s)
        {
            s = s.Trim();
            if (s.StartsWith("```", StringComparison.Ordinal))
            {
                int nl = s.IndexOf('\n');
                if (nl > 0) { s = s.Substring(nl + 1); }
                int end = s.LastIndexOf("```", StringComparison.Ordinal);
                if (end >= 0) { s = s.Substring(0, end); }
            }
            return s.Trim();
        }

        // ------------------------------------------------------------------
        // 1) Quiz pictures
        // ------------------------------------------------------------------

        /// <summary>Ask the AI for a short English search phrase for the question. skip = no sensible picture exists.</summary>
        public static string ImageKeyword(string subject, string question, string optionA, string optionB, out bool skip)
        {
            string prompt =
                "You help a school quiz website for children (ages 11-14) choose one photo for a quiz question.\n"
                + "Subject: " + subject + "\n"
                + "Question (may be in Burmese): " + question + "\n"
                + "Answer choices: " + optionA + " / " + optionB + "\n\n"
                + "Reply with JSON only, in this exact shape:\n"
                + "{\"keyword\":\"2 to 4 English words naming ONE concrete thing that can be photographed or drawn (for a Wikimedia Commons search)\",\"skip\":false}\n"
                + "Set \"skip\" to true (and keyword to an empty string) if no useful picture exists, e.g. pure arithmetic, grammar or abstract questions.";

            string text = StripFences(Generate(prompt, true, false, 0.2, null));
            Dictionary<string, object> d = null;
            try { d = AsDict(Json().DeserializeObject(text)); }
            catch (Exception) { }
            if (d == null) { throw new AiException("The AI answer could not be read. Please try again."); }

            string keyword = Convert.ToString(Get(d, "keyword"), CultureInfo.InvariantCulture);
            object s = Get(d, "skip");
            skip = (s is bool && (bool)s) || string.IsNullOrWhiteSpace(keyword);
            return keyword == null ? "" : keyword.Trim();
        }

        /// <summary>Search Wikimedia Commons for photos (jpg/png) and return up to "max" candidates.</summary>
        public static List<ImageCandidate> FindImages(string keyword, int max)
        {
            List<ImageCandidate> result = new List<ImageCandidate>();
            if (string.IsNullOrWhiteSpace(keyword)) { return result; }

            string url = "https://commons.wikimedia.org/w/api.php?action=query&format=json&generator=search"
                + "&gsrnamespace=6&gsrlimit=15&prop=imageinfo&iiprop=url%7Cmime%7Cextmetadata&iiurlwidth=640"
                + "&gsrsearch=" + Uri.EscapeDataString(keyword + " filetype:bitmap");

            string resp = Http("GET", url, null, null, 30000);
            Dictionary<string, object> root = AsDict(Json().DeserializeObject(resp));
            Dictionary<string, object> pages = AsDict(Get(AsDict(Get(root, "query")), "pages"));
            if (pages == null) { return result; }

            List<KeyValuePair<int, Dictionary<string, object>>> ranked = new List<KeyValuePair<int, Dictionary<string, object>>>();
            foreach (KeyValuePair<string, object> kv in pages)
            {
                Dictionary<string, object> page = AsDict(kv.Value);
                if (page == null) { continue; }
                int idx;
                int.TryParse(Convert.ToString(Get(page, "index"), CultureInfo.InvariantCulture), out idx);
                ranked.Add(new KeyValuePair<int, Dictionary<string, object>>(idx, page));
            }

            foreach (KeyValuePair<int, Dictionary<string, object>> r in ranked.OrderBy(x => x.Key))
            {
                if (result.Count >= max) { break; }
                List<object> infos = AsList(Get(r.Value, "imageinfo"));
                if (infos.Count == 0) { continue; }
                Dictionary<string, object> info = AsDict(infos[0]);

                string mime = Convert.ToString(Get(info, "mime"), CultureInfo.InvariantCulture);
                if (mime != "image/jpeg" && mime != "image/png") { continue; }

                string thumb = Convert.ToString(Get(info, "thumburl"), CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(thumb) || !thumb.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) { continue; }

                Dictionary<string, object> meta = AsDict(Get(info, "extmetadata"));
                string license = MetaValue(meta, "LicenseShortName");
                if (!IsReusable(license)) { continue; }

                ImageCandidate c = new ImageCandidate();
                c.Title = Convert.ToString(Get(r.Value, "title"), CultureInfo.InvariantCulture);
                c.ThumbUrl = thumb;
                c.PageUrl = Convert.ToString(Get(info, "descriptionurl"), CultureInfo.InvariantCulture);
                c.License = license;
                string artist = MetaValue(meta, "Artist");
                if (artist.Length > 80) { artist = artist.Substring(0, 80); }
                c.Credit = (string.IsNullOrEmpty(artist) ? "Wikimedia Commons" : artist + " / Wikimedia Commons")
                         + (string.IsNullOrEmpty(license) ? "" : ", " + license);
                result.Add(c);
            }
            return result;
        }

        private static string MetaValue(Dictionary<string, object> meta, string key)
        {
            string v = Convert.ToString(Get(AsDict(Get(meta, key)), "value"), CultureInfo.InvariantCulture);
            if (v == null) { return ""; }
            v = Regex.Replace(v, "<.*?>", "");
            v = WebUtility.HtmlDecode(v);
            return Regex.Replace(v, @"\s+", " ").Trim();
        }

        /// <summary>Only public-domain / Creative Commons pictures (they can be shown with a credit line).</summary>
        private static bool IsReusable(string license)
        {
            if (string.IsNullOrEmpty(license)) { return false; }
            string l = license.ToUpperInvariant();
            if (l.Contains("NC") || l.Contains("ND")) { return false; }
            return l.StartsWith("CC") || l.StartsWith("PUBLIC DOMAIN") || l.StartsWith("PD");
        }

        // ------------------------------------------------------------------
        // 2) Typing paragraphs
        // ------------------------------------------------------------------

        public static List<string> TypingParagraphs(string lang, int count, string topic)
        {
            if (string.IsNullOrWhiteSpace(topic)) { topic = "history, geography and science for middle-school students"; }
            string prompt;
            if (lang == "my")
            {
                prompt = "Write " + count + " different practice paragraphs for a typing lesson, in the Myanmar (Burmese) language, Unicode, "
                    + "with correct standard spelling. Audience: middle-school students (ages 11-14). Topic: " + topic + ". "
                    + "Each paragraph is 3 to 4 simple, factual, child-safe sentences. "
                    + "Use only Myanmar letters, the signs ၊ and ။, and normal spaces between phrases. "
                    + "No digits, no English words, no quotation marks, no line breaks, no emoji. "
                    + "Reply with JSON only: an array of " + count + " strings.";
            }
            else
            {
                prompt = "Write " + count + " different practice paragraphs for an English typing lesson. "
                    + "Audience: middle-school students (ages 11-14). Topic: " + topic + ". "
                    + "Each paragraph is 45 to 70 words of simple, factual, child-safe sentences. "
                    + "Use only letters, spaces and these punctuation marks: . , ? ' - "
                    + "No digits, no quotation marks, no line breaks, no emoji. "
                    + "Reply with JSON only: an array of " + count + " strings.";
            }

            string text = StripFences(Generate(prompt, true, false, 0.9, null));
            object parsed;
            try { parsed = Json().DeserializeObject(text); }
            catch (Exception) { throw new AiException("The AI answer could not be read. Please try again."); }

            List<string> result = new List<string>();
            foreach (object o in AsList(parsed))
            {
                string p = CleanParagraph(Convert.ToString(o, CultureInfo.InvariantCulture));
                if (p.Length >= 20) { result.Add(p); }
            }
            if (result.Count == 0) { throw new AiException("The AI did not return any usable paragraph. Please try again."); }
            return result;
        }

        private static string CleanParagraph(string p)
        {
            if (p == null) { return ""; }
            p = p.Replace("​", "").Replace("‌", "").Replace("‍", "").Replace("﻿", "");
            p = p.Replace('‘', '\'').Replace('’', '\'').Replace('“', '"').Replace('”', '"');
            p = p.Replace('–', '-').Replace('—', '-');
            p = Regex.Replace(p, @"\s+", " ");
            return p.Trim();
        }

        // ------------------------------------------------------------------
        // 3) Education information (Google Search grounded)
        // ------------------------------------------------------------------

        public static NewsResult EducationNews(string lang, int count, string focus)
        {
            string language = lang == "my" ? "Myanmar (Burmese, Unicode)" : "simple English";
            if (string.IsNullOrWhiteSpace(focus)) { focus = "general school learning"; }

            string prompt =
                "Today is " + DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ". "
                + "Use Google Search to find recent, reliable education information (roughly the last 3 months) that is useful for "
                + "middle-school students (ages 11-14), their parents and teachers: for example new learning methods, science and "
                + "technology explained simply, study skills, scholarships and exams, safe and sensible use of AI in school.\n"
                + "Focus: " + focus + ".\n"
                + "Write " + count + " items in " + language + ". Keep it child-safe, factual and neutral: no politics, no violence, "
                + "no advertising. Only state what the search results support; do not invent facts.\n\n"
                + "Output EXACTLY this plain-text format and nothing else (no markdown), one block per item:\n"
                + "=== ITEM\n"
                + "TITLE: <short headline>\n"
                + "TOPIC: <one or two words>\n"
                + "SUMMARY: <2 to 4 short sentences in simple words>\n";

            NewsResult result = new NewsResult();
            List<KeyValuePair<string, string>> sources = new List<KeyValuePair<string, string>>();
            string text = Generate(prompt, false, true, 0.4, sources);

            string[] blocks = Regex.Split(text, @"===\s*ITEM", RegexOptions.IgnoreCase);
            foreach (string block in blocks)
            {
                string title = Field(block, "TITLE", "TOPIC|SUMMARY");
                string topic = Field(block, "TOPIC", "TITLE|SUMMARY");
                string summary = Field(block, "SUMMARY", "TITLE|TOPIC");
                if (title.Length == 0 || summary.Length == 0) { continue; }
                NewsItem item = new NewsItem();
                item.Title = title;
                item.Topic = topic;
                item.Summary = summary;
                result.Items.Add(item);
                if (result.Items.Count >= count) { break; }
            }
            if (result.Items.Count == 0) { throw new AiException("The AI answer was not in the expected format. Please try again."); }

            foreach (KeyValuePair<string, string> s in sources.Take(6)) { result.Sources.Add(s); }
            return result;
        }

        private static string Field(string block, string name, string stopAt)
        {
            Match m = Regex.Match(block,
                @"(?:^|\n)\s*\**" + name + @"\**\s*:\s*(.*?)(?=\n\s*\**(?:" + stopAt + @")\**\s*:|\z)",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);
            if (!m.Success) { return ""; }
            string v = m.Groups[1].Value.Replace("**", "");
            return Regex.Replace(v, @"\s+", " ").Trim();
        }
    }
}
