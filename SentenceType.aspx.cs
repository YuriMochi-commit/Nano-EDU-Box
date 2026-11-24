using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

namespace EDUBox
{
    public partial class SentenceType : System.Web.UI.Page
    {
        private const string Language = "en";

        private const string FallbackText =
            "Typing every day makes you faster. Keep your fingers on the home row, look at the screen and not at the keys, and slow down a little to avoid mistakes.";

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
