using System;
using System.Web.UI;

namespace EDUBox
{
    public partial class StateClick : System.Web.UI.Page
    {
        private static readonly string[] Regions = new string[]
{
    "ကချင် ပြည်နယ်",   // Kachin State
    "စစ်ကိုင်း တိုင်းဒေသကြီး", // Sagaing District
    "ရှမ်း ပြည်နယ်",   // Shan State
    "ချင်း ပြည်နယ်",   // Chin State
    "မကွေး တိုင်းဒေသကြီး", // Magway District
    "နေပြည်တော်",     // Nay Pyi Taw
    "ရခိုင် ပြည်နယ်",   // Rakhine State
    "ပဲခူး တိုင်းဒေသကြီး", // Bago District
    "ဧရာဝတီ တိုင်းဒေသကြီး", // Ayeyarwady District
    "ကယား ပြည်နယ်",   // Kayah State
    "ကရင် ပြည်နယ်",   // Kayin State
    "မွန် ပြည်နယ်",    // Mon State
    "ရန်ကုန် တိုင်းဒေသကြီး", // Yangon District
    "မန္တလေး တိုင်းဒေသကြီး", // Mandalay District
    "တနင်္သာရီ တိုင်းဒေသကြီး" // Tanintharyi District
};


        private const int GameSeconds = 30;

        // State lives in ViewState (per page instance) instead of Session:
        //  - Session["Score"] used to be shared with the quiz page,
        //  - Session["TimeLeft"] was null after the session expired -> NullReferenceException on the next timer tick.
        private int Score
        {
            get { return (int)(ViewState["Score"] ?? 0); }
            set { ViewState["Score"] = value; }
        }

        private int TimeLeft
        {
            get { return (int)(ViewState["TimeLeft"] ?? 0); }
            set { ViewState["TimeLeft"] = value; }
        }

        private bool Finished
        {
            get { return (bool)(ViewState["Finished"] ?? false); }
            set { ViewState["Finished"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ResetGame();
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            foreach (string region in Regions)
            {
                ClientScript.RegisterForEventValidation(lnkRegionPostback.UniqueID, region);
            }
            base.Render(writer);
        }

        private void ResetGame()
        {
            Score = 0;
            TimeLeft = GameSeconds;
            Finished = false;
            lblScore.Text = "0";
            lblTimer.Text = GameSeconds.ToString();   // used to say 20 while the real limit was 30
            lblClicked.Text = "None";
            pnlFinish.Visible = false;
            Timer1.Enabled = true;
            SetRandomTarget();
        }

        // Timer tick every second
        protected void Timer1_Tick(object sender, EventArgs e)
        {
            if (Finished) { Timer1.Enabled = false; return; }

            int timeLeft = TimeLeft - 1;
            TimeLeft = timeLeft;
            lblTimer.Text = Math.Max(timeLeft, 0).ToString();

            if (timeLeft <= 0)
            {
                Finished = true;
                Timer1.Enabled = false;
                pnlFinish.Visible = true;
                lblFinalScore.Text = Score.ToString();
                lblGrade.Text = GetGrade(Score);
            }
        }

        // Handle image map click postback
        protected void lnkRegionPostback_Click(object sender, EventArgs e)
        {
            if (Finished) return;                       // clicks after the time is up don't count

            string clickedRegion = Request["__EVENTARGUMENT"];
            lblClicked.Text = Server.HtmlEncode(clickedRegion ?? "");

            if (clickedRegion == lblTargetRegion.Text)
            {
                Score = Score + 1;
            }
            else
            {
                Score = Math.Max(0, Score - 1);         // a wrong click costs a point, but never below zero
            }
            lblScore.Text = Score.ToString();
            SetRandomTarget();
        }

        // Retry button
        protected void btnRetry_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        // Set a new random target region (never the same one twice in a row)
        private void SetRandomTarget()
        {
            string previous = lblTargetRegion.Text;
            string next;
            do
            {
                next = Regions[PageHelpers.NextInt(Regions.Length)];
            }
            while (next == previous && Regions.Length > 1);
            lblTargetRegion.Text = next;
        }

        // Simple grade logic
        private string GetGrade(int score)
        {
            if (score >= 8) return "A+";
            if (score >= 6) return "A";
            if (score >= 4) return "B";
            if (score >= 2) return "C";
            return "D";
        }
    }
}
