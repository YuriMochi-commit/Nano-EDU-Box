using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

namespace EDUBox
{
    public partial class MyanCharTypo : System.Web.UI.Page
    {
        private const string Language = "my";

        private const string FallbackText =
            "မြန်မာနိုင်ငံသည် အရှေ့တောင်အာရှတွင် တည်ရှိသည်။ နေ့စဉ် လေ့ကျင့်ခြင်းဖြင့် စာရိုက်မြန်လာမည်။";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // HTML-encode: the text goes straight into the page.
                myLiteralControl.Text = HttpUtility.HtmlEncode(GetParagraph());
            }
        }

        /// <summary>A random paragraph of this language from Firestore (collection "typingParagraphs").</summary>
        private string GetParagraph()
        {
            try
            {
                List<FbDoc> list = FirebaseService.Query("typingParagraphs", "lang", Language, null);
                List<string> texts = new List<string>();
                foreach (FbDoc d in list)
                {
                    string t = d.Str("text").Trim();
                    if (t.Length > 0) { texts.Add(t); }
                }
                if (texts.Count > 0)
                {
                    // Pick among ALL paragraphs. (The old code asked for Id 0..4, but ids start at 1, so one pick returned nothing,
                    // and the Myanmar page always returned the first row.)
                    return texts[PageHelpers.NextInt(texts.Count)];
                }
            }
            catch (FirebaseException)
            {
                // Firebase not set up yet / offline: fall back to the built-in sample text below.
            }
            return FallbackText;
        }
    }
}
