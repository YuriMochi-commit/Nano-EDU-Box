using System;
using System.Collections.Generic;

namespace EDUBox
{
    /// <summary>
    /// One-click starter data for a brand-new Firestore project: the 12 grades, the subject cards
    /// (the pictures already in /IMG), the typing menu and some practice paragraphs.
    /// Running it twice is safe: every document has a fixed id, so it just overwrites itself.
    /// Quiz QUESTIONS are not included - import them with the Excel upload in the dashboard.
    /// </summary>
    public static class SeedData
    {
        // Grade number -> picture (kept exactly as in the old SQL data)
        private static readonly string[] GradeImages = new string[]
        {
            "g7.png", "g6.png", "g3.png", "g4.png", "g5.png", "g2.png",
            "g1.png", "g8.png", "g9.png", "g10.png", "g11.png", "g12.png"
        };

        // code, Myanmar display name
        private static readonly string[][] SubjectNames = new string[][]
        {
            new string[] { "eng", "အင်္ဂလိပ်စာ" },
            new string[] { "science", "သိပ္ပံ" },
            new string[] { "math", "သင်္ချာ" },
            new string[] { "manner", "ကျင့်ဝတ်" },
            new string[] { "lumuyae", "လူမှုရေး" },
            new string[] { "geo", "ပထဝီဝင်" },
            new string[] { "history", "သမိုင်း" },
            new string[] { "bio", "ဇီဝဗေဒ" },
            new string[] { "chem", "ဓာတုဗေဒ" },
            new string[] { "physics", "ရူပဗေဒ" }
        };

        // Which subject pictures exist for which grade (files IMG/g{grade}{code}.png)
        private static readonly string[][] SubjectsPerGrade = new string[][]
        {
            new string[] { "eng", "science", "math" },            // Grade 1
            new string[] { "manner", "lumuyae", "science" },      // Grade 2
            new string[] { "manner", "lumuyae", "science" },      // Grade 3
            new string[] { "lumuyae", "science" },                // Grade 4
            new string[] { "math", "lumuyae", "science" },        // Grade 5
            new string[] { "geo", "history", "science" },         // Grade 6
            new string[] { "geo", "history", "science" },         // Grade 7
            new string[] { "geo", "history", "science" },         // Grade 8
            new string[] { "geo", "history", "science" },         // Grade 9
            new string[] { "bio", "chem", "physics" },            // Grade 10
            new string[] { "bio", "chem", "physics" },            // Grade 11
            new string[] { "bio", "chem", "physics" }             // Grade 12
        };

        private static readonly string[][] TypingMenu = new string[][]
        {
            // id, title, picture, page
            new string[] { "t1", "English Sentence Typing", "~/IMG/inter.png", "SentenceType" },
            new string[] { "t2", "Myanmar Paragraph Typing", "~/IMG/pp.png", "MyanCharTypo" },
            new string[] { "t3", "Balloon Letters", "~/IMG/char.png", "CharTyping" },
            new string[] { "t4", "Myanmar Letters", "~/IMG/Ka.png", "EachOfMyanmarChar" }
        };

        private static readonly string[] EnglishTexts = new string[]
        {
            "The quick brown fox jumps over the lazy dog. Typing practice every day will make you faster and more accurate.",
            "Myanmar has many beautiful places such as Bagan, Inle Lake and Ngapali Beach. Students learn about history and geography at school.",
            "A good student listens carefully, asks questions and never gives up. Small steps every day lead to big success.",
            "Computers help us to learn new things. We can read books, watch lessons and practice typing on them.",
            "The sun rises in the east and sets in the west. Plants need water, air and sunlight to grow healthy and strong."
        };

        private static readonly string[] MyanmarTexts = new string[]
        {
            "မြန်မာနိုင်ငံသည် အရှေ့တောင်အာရှတွင် တည်ရှိသည်။ မြို့တော်မှာ နေပြည်တော် ဖြစ်သည်။",
            "စာကြိုးစားသူသည် အောင်မြင်မှုကို ရရှိမည်။ နေ့စဉ် လေ့ကျင့်ခြင်းသည် တိုးတက်မှု၏ အခြေခံ ဖြစ်သည်။",
            "ကျောင်းသားများသည် ကွန်ပျူတာကို အသုံးပြု၍ စာရိုက်ခြင်း လေ့ကျင့်ကြသည်။ များများလေ့ကျင့်လျှင် မြန်လာမည်။",
            "ဧရာဝတီမြစ်သည် မြန်မာနိုင်ငံ၏ အရှည်ဆုံးမြစ် ဖြစ်သည်။ မြစ်ဝှမ်းဒေသတွင် စပါးစိုက်ပျိုးကြသည်။",
            "ဗဟုသုတ ရှာဖွေခြင်းသည် ဘဝကို လင်းလက်စေသည်။ စာအုပ်ဖတ်ခြင်းသည် စိတ်ကို ကြည်လင်စေသည်။"
        };

        private static string SubjectName(string code)
        {
            foreach (string[] pair in SubjectNames)
            {
                if (pair[0] == code) { return pair[1]; }
            }
            return code;
        }

        /// <summary>Write the starter data. Returns a short report for the dashboard.</summary>
        public static string Run(string idToken)
        {
            // ---- grades
            List<string> ids = new List<string>();
            List<Dictionary<string, object>> docs = new List<Dictionary<string, object>>();
            for (int g = 1; g <= 12; g++)
            {
                Dictionary<string, object> d = new Dictionary<string, object>();
                d["name"] = "Grade " + g;
                d["image"] = "~/IMG/" + GradeImages[g - 1];
                d["order"] = g;
                ids.Add(g.ToString());
                docs.Add(d);
            }
            FirebaseService.SetMany("grades", ids, docs, idToken);
            int gradeCount = ids.Count;

            // ---- subjects
            ids = new List<string>();
            docs = new List<Dictionary<string, object>>();
            for (int g = 1; g <= 12; g++)
            {
                string[] codes = SubjectsPerGrade[g - 1];
                for (int k = 0; k < codes.Length; k++)
                {
                    Dictionary<string, object> d = new Dictionary<string, object>();
                    d["gradeId"] = g.ToString();
                    d["name"] = SubjectName(codes[k]);
                    d["code"] = codes[k];
                    d["image"] = "~/IMG/g" + g + codes[k] + ".png";
                    d["order"] = k + 1;
                    ids.Add(g + "-" + codes[k]);
                    docs.Add(d);
                }
            }
            FirebaseService.SetMany("subjects", ids, docs, idToken);
            int subjectCount = ids.Count;

            // ---- typing menu
            ids = new List<string>();
            docs = new List<Dictionary<string, object>>();
            for (int t = 0; t < TypingMenu.Length; t++)
            {
                Dictionary<string, object> d = new Dictionary<string, object>();
                d["type"] = TypingMenu[t][1];
                d["image"] = TypingMenu[t][2];
                d["typename"] = TypingMenu[t][3];
                d["order"] = t + 1;
                ids.Add(TypingMenu[t][0]);
                docs.Add(d);
            }
            FirebaseService.SetMany("typing", ids, docs, idToken);
            int typingCount = ids.Count;

            // ---- paragraphs
            ids = new List<string>();
            docs = new List<Dictionary<string, object>>();
            for (int i = 0; i < EnglishTexts.Length; i++)
            {
                Dictionary<string, object> d = new Dictionary<string, object>();
                d["lang"] = "en";
                d["text"] = EnglishTexts[i];
                ids.Add("en" + (i + 1));
                docs.Add(d);
            }
            for (int i = 0; i < MyanmarTexts.Length; i++)
            {
                Dictionary<string, object> d = new Dictionary<string, object>();
                d["lang"] = "my";
                d["text"] = MyanmarTexts[i];
                ids.Add("my" + (i + 1));
                docs.Add(d);
            }
            FirebaseService.SetMany("typingParagraphs", ids, docs, idToken);

            return "Starter data saved: " + gradeCount + " grades, " + subjectCount + " subjects, "
                + typingCount + " typing items, " + ids.Count + " paragraphs.";
        }
    }
}
