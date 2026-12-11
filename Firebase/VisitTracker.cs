using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;

namespace EDUBox
{
    /// <summary>
    /// Counts website visits. One small document per browser session is added to the Firestore
    /// collection "visits" (fields: visitorId, day, page, createdAt). The visitorId comes from a
    /// long-lived cookie, so "unique visitors" means different browsers/phones, not people.
    /// Nothing personal is stored (no IP address, no user agent).
    /// </summary>
    public static class VisitTracker
    {
        private const string CookieName = "nebvid";
        private static readonly Regex Bots = new Regex("bot|crawl|spider|slurp|monitor|uptime|preview|facebookexternalhit|headless", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>Myanmar local date (UTC+6:30) as yyyy-MM-dd.</summary>
        public static string DayOf(DateTime utc)
        {
            return utc.AddHours(6.5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        /// <summary>Call from Session_Start. Never throws and never slows the page (writes in the background).</summary>
        public static void Track(HttpContext ctx)
        {
            try
            {
                if (ctx == null || ctx.Request == null || !FirebaseService.IsConfigured) { return; }
                string path = (ctx.Request.Path ?? "").ToLowerInvariant();
                if (path.Contains("admin") || path.Contains("login")) { return; }       // do not count the admin
                string ua = ctx.Request.UserAgent ?? "";
                if (ua.Length == 0 || Bots.IsMatch(ua)) { return; }                       // search engines, uptime checks
                if (!string.Equals(ctx.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase)) { return; }

                string visitor = null;
                HttpCookie c = ctx.Request.Cookies[CookieName];
                if (c != null && Regex.IsMatch(c.Value ?? "", "^[a-f0-9]{32}$")) { visitor = c.Value; }
                if (visitor == null)
                {
                    visitor = Guid.NewGuid().ToString("N");
                    HttpCookie nc = new HttpCookie(CookieName, visitor);
                    nc.Expires = DateTime.UtcNow.AddYears(1);
                    nc.HttpOnly = true;
                    ctx.Response.Cookies.Add(nc);
                }

                string page = System.IO.Path.GetFileName(ctx.Request.Path ?? "");
                if (string.IsNullOrEmpty(page)) { page = "index.aspx"; }
                if (page.Length > 60) { page = page.Substring(0, 60); }

                Dictionary<string, object> f = new Dictionary<string, object>();
                f["visitorId"] = visitor;
                f["day"] = DayOf(DateTime.UtcNow);
                f["page"] = page;
                f["createdAt"] = DateTime.UtcNow;

                ThreadPool.QueueUserWorkItem(delegate
                {
                    try { FirebaseService.Create("visits", null, f, null); }
                    catch (Exception) { /* counting must never break the site */ }
                });
            }
            catch (Exception) { }
        }

        public class DayStat
        {
            public string Day;
            public int Visits;
            public int Visitors;
        }

        public class Summary
        {
            public int TotalVisits;
            public int VisitsToday;
            public int VisitorsToday;
            public int Visits7;
            public int Visitors7;
            public List<DayStat> Days = new List<DayStat>();   // newest first
        }

        /// <summary>Totals for the admin dashboard (last 7 days read document by document, all-time total is a cheap count).</summary>
        public static Summary Load(string idToken)
        {
            Summary s = new Summary();
            s.TotalVisits = FirebaseService.Count("visits", idToken);

            HashSet<string> all7 = new HashSet<string>();
            for (int i = 0; i < 7; i++)
            {
                string day = DayOf(DateTime.UtcNow.AddDays(-i));
                List<FbDoc> docs = FirebaseService.Query("visits", "day", day, idToken);
                HashSet<string> uniq = new HashSet<string>(docs.Select(d => d.Str("visitorId")));
                foreach (string u in uniq) { all7.Add(u); }
                DayStat ds = new DayStat();
                ds.Day = day;
                ds.Visits = docs.Count;
                ds.Visitors = uniq.Count;
                s.Days.Add(ds);
                s.Visits7 += docs.Count;
                if (i == 0) { s.VisitsToday = docs.Count; s.VisitorsToday = uniq.Count; }
            }
            s.Visitors7 = all7.Count;
            return s;
        }
    }
}
