using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;

namespace EDUBox
{
    /// <summary>Small helpers shared by the pages.</summary>
    public static class PageHelpers
    {
        private static readonly Random Rng = new Random();
        private static readonly object RngLock = new object();

        /// <summary>Thread-safe replacement for "new Random()" (which repeats values when created in quick succession).</summary>
        public static int NextInt(int maxExclusive)
        {
            lock (RngLock) { return Rng.Next(maxExclusive); }
        }

        public static void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = NextInt(i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        /// <summary>Red bar at the top of the page (used when Firebase cannot be reached).</summary>
        public static void ShowBanner(Page page, string message)
        {
            string js = "(function(){var d=document.createElement('div');"
                + "d.style.cssText='position:fixed;top:0;left:0;right:0;z-index:99999;background:#b00020;color:#fff;padding:10px 16px;font:14px sans-serif;text-align:center';"
                + "d.textContent='" + HttpUtility.JavaScriptStringEncode(message) + "';document.body.appendChild(d);})();";
            ScriptManager sm = ScriptManager.GetCurrent(page);
            if (sm != null && sm.IsInAsyncPostBack)
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "fbBanner", js, true);
            }
            else
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "fbBanner", js, true);
            }
        }

        /// <summary>alert() that is safe for any text and works inside UpdatePanels.</summary>
        public static void Alert(Page page, string message)
        {
            string js = "alert('" + HttpUtility.JavaScriptStringEncode(message) + "');";
            ScriptManager.RegisterStartupScript(page, page.GetType(), "alert" + Guid.NewGuid().ToString("N"), js, true);
        }

        /// <summary>Only letters, digits, '-' and '_' (what Firestore ids look like). Blocks junk in query strings.</summary>
        public static bool IsSafeId(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > 64) { return false; }
            foreach (char c in id)
            {
                if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_')) { return false; }
            }
            return true;
        }

        /// <summary>Build a DataTable with string columns from Firestore documents (for Repeater / GridView).</summary>
        public static DataTable ToTable(IEnumerable<FbDoc> docs, string[] columns, string[] fieldNames)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(string));
            foreach (string c in columns) { dt.Columns.Add(c, typeof(string)); }
            foreach (FbDoc d in docs)
            {
                DataRow row = dt.NewRow();
                row["Id"] = d.Id;
                for (int i = 0; i < columns.Length; i++) { row[columns[i]] = d.Str(fieldNames[i]); }
                dt.Rows.Add(row);
            }
            return dt;
        }
    }
}
