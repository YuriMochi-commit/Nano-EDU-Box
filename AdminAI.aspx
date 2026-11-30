<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminAI.aspx.cs" Inherits="EDUBox.AdminAI" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>AI Assistant - Admin Dashboard</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
/* Same look as AdminDashBoard.aspx */
* { margin: 0; padding: 0; box-sizing: border-box; font-family: 'Segoe UI', 'Myanmar Text', Tahoma, Geneva, Verdana, sans-serif; }
body { background-color: #f5f7f9; color: #333; display: flex; min-height: 100vh; flex-direction: row; }

.sidebar { width: 250px; background-color: #00712D; color: white; padding: 20px 0; height: 100vh; position: fixed; overflow-y: auto; transition: all 0.3s ease; z-index: 1000; }
.logo { text-align: center; padding: 20px; font-size: 24px; font-weight: bold; border-bottom: 1px solid #658c5f; margin-bottom: 20px; }
.menu-item { padding: 15px 20px; display: flex; align-items: center; color: white; text-decoration: none; transition: all 0.3s; border-left: 4px solid transparent; cursor: pointer; }
.menu-item i { margin-right: 10px; font-size: 18px; }
.menu-item:hover, .menu-item.active { background-color: #5A8055; border-left: 4px solid #FFF085; }
.submenu-item { padding: 12px 20px 12px 54px; display: block; color: white; text-decoration: none; transition: all 0.3s; font-size: 14px; }
.submenu-item:hover { background-color: #5A8055; }
.hamburger { display: none; font-size: 28px; color: white; padding: 10px 20px; cursor: pointer; background: #00712D; }

.main-content { width: calc(100vw - 250px); margin-left: 250px; padding: 20px; transition: all 0.3s ease; }
.header { display: flex; justify-content: space-between; align-items: center; padding: 15px 20px; background-color: white; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); margin-bottom: 20px; }
.section-title { color: #52734D; margin-bottom: 15px; }

.card { background-color: white; border-radius: 8px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); padding: 20px; margin-bottom: 20px; }
.card h3.section-title { font-size: 20px; margin-bottom: 6px; }
.hint { color: #666; font-size: 14px; margin-bottom: 15px; }
.form-row { display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 10px; }
.form-label { display: block; margin-bottom: 5px; font-weight: 500; color: #52734D; font-size: 14px; }
.form-control { padding: 10px; border: 1px solid #ddd; border-radius: 4px; font-size: 16px; background: #fff; min-width: 140px; }
.form-control:focus { outline: none; border-color: #52734D; box-shadow: 0 0 5px rgba(82, 115, 77, 0.5); }
.form-control.wide { min-width: 300px; }

.btn { padding: 10px 15px; border: none; border-radius: 4px; cursor: pointer; font-size: 16px; font-weight: 500; }
.btn-primary { background-color: #52734D; color: #FFF085; }
.btn-primary:hover { background-color: #5A8055; }
.btn-ok { background-color: #00712D; color: #fff; }
.btn-ok:hover { background-color: #005a24; }
.btn-no { background-color: #9aa5a0; color: #fff; }
.btn-no:hover { background-color: #7d8a84; }
.btn-del { background-color: #c0392b; color: #fff; }
.btn-del:hover { background-color: #a5281c; }

.msg { padding: 12px 15px; border-radius: 6px; margin-bottom: 15px; font-size: 15px; }
.msg.ok { background: #e3f4e8; color: #14532d; border-left: 4px solid #00712D; }
.msg.err { background: #fdeaea; color: #7f1d1d; border-left: 4px solid #c0392b; }
.warn { background: #FFF9E6; color: #6b4e00; padding: 12px 15px; border-radius: 6px; margin-bottom: 15px; font-size: 15px; border-left: 4px solid #FFF085; }
.log { background: #f1f4f2; border-radius: 6px; padding: 10px 14px; margin-bottom: 15px; font-size: 13px; color: #333; line-height: 1.7; }
.log div { border-bottom: 1px dashed #d4dbd7; padding: 3px 0; }
.log div:last-child { border-bottom: none; }

.item { border: 1px solid #e3e8e5; border-radius: 8px; padding: 14px; margin-top: 12px; display: flex; gap: 16px; flex-wrap: wrap; background: #fcfdfc; }
.item img { width: 200px; height: auto; max-height: 160px; object-fit: cover; border-radius: 6px; background: #eee; }
.item .body { flex: 1; min-width: 220px; }
.item .meta { font-size: 13px; color: #666; margin: 4px 0; }
.item .acts { margin-top: 10px; display: flex; gap: 8px; flex-wrap: wrap; }
.item .text { white-space: pre-wrap; font-size: 16px; }
.none { display: block; color: #888; font-size: 14px; margin-top: 12px; }
.src { font-size: 12px; color: #555; margin-top: 8px; }
.src a { color: #00712D; }
h4.sub { margin: 20px 0 0; color: #52734D; }

@media (max-width: 992px) { .sidebar { width: 200px; } .main-content { width: calc(100vw - 200px); margin-left: 200px; } }
@media (max-width: 768px) {
    body { flex-direction: column; }
    .hamburger { display: block; }
    .sidebar { position: absolute; left: -100%; top: 0; width: 250px; height: 100vh; z-index: 1000; }
    .sidebar.show { left: 0; }
    .main-content { width: 100%; margin-left: 0; padding: 15px; }
    .form-control.wide { min-width: 100%; }
    .item img { width: 100%; max-height: none; }
}
    </style>
    <script>
        // Go to a section of the Admin Dashboard (the dashboard remembers the last section in localStorage)
        function goDash(id) {
            try { localStorage.setItem("activeSection", id); } catch (e) { }
            window.location.href = "AdminDashBoard.aspx";
            return false;
        }
        document.addEventListener("DOMContentLoaded", function () {
            var h = document.createElement("div");
            h.className = "hamburger";
            h.innerHTML = '<i class="fas fa-bars"></i>';
            document.body.insertBefore(h, document.body.firstChild);
            var sb = document.querySelector(".sidebar");
            h.addEventListener("click", function () { sb.classList.toggle("show"); });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Sidebar (same menu as the Admin Dashboard) -->
        <div class="sidebar">
            <div class="logo">Admin Panel</div>
            <a href="#" class="menu-item" onclick="return goDash('dashboard');"><i class="fas fa-tachometer-alt"></i> Dashboard</a>
            <a href="#" class="menu-item" onclick="return goDash('quiz-add');"><i class="fas fa-scroll"></i> Quiz Add</a>
            <a href="#" class="menu-item" onclick="return goDash('grade-view');"><i class="fas fa-graduation-cap"></i> View All Grade</a>
            <a href="#" class="menu-item" onclick="return goDash('excel-upload-section');"><i class="fas fa-file-excel"></i> Upload Excel</a>
            <a href="#" class="menu-item" onclick="return goDash('subject-view');"><i class="fas fa-book"></i> Add &amp; View All Subject</a>
            <a href="AdminAI.aspx" class="menu-item active"><i class="fas fa-wand-magic-sparkles"></i> AI Assistant</a>
            <a href="#sec-pics" class="submenu-item">Quiz pictures</a>
            <a href="#sec-typing" class="submenu-item">Typing paragraphs</a>
            <a href="#sec-news" class="submenu-item">Education information</a>
            <a href="EduNews.aspx" target="_blank" class="menu-item"><i class="fas fa-newspaper"></i> View Education News</a>
            <a href="LoginForm.aspx?logout=1" class="menu-item"><i class="fas fa-right-from-bracket"></i> Logout</a>
        </div>

        <!-- Main content -->
        <div class="main-content">
            <div class="header">
                <h2>&#129302; AI Assistant &mdash; <%= Session["AdminName"] %></h2>
            </div>

            <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="msg"></asp:Label>
            <asp:Literal ID="litLog" runat="server"></asp:Literal>

            <asp:Panel ID="pnlNoKey" runat="server" CssClass="warn" Visible="false">
                The Gemini API key is not set yet, so the AI buttons will not work.
                Create the file <b>secrets.config</b> next to Web.config as described in FIREBASE_SETUP.md (part 8).
            </asp:Panel>

            <div class="card">
                <h3 class="section-title">Check the connection</h3>
                <p class="hint">Press this first. It tests the Gemini key, the Wikimedia picture search and Firebase, and tells you which one fails.</p>
                <asp:Button ID="btnTestAi" runat="server" Text="Test AI connection" CssClass="btn btn-primary" OnClick="btnTestAi_Click" />
            </div>

            <!-- ============ 1. QUIZ PICTURES ============ -->
            <div class="card" id="sec-pics">
                <h3 class="section-title">1. Pictures for quiz questions</h3>
                <p class="hint">
                    The AI reads each question that has no picture, picks a search phrase, and finds free pictures on Wikimedia Commons.
                    Nothing is shown to students until you press <b>Use this picture</b>.
                </p>
                <div class="form-row">
                    <div>
                        <label class="form-label">Grade</label>
                        <asp:DropDownList ID="ddlImgGrade" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div>
                        <label class="form-label">Questions per run</label>
                        <asp:DropDownList ID="ddlImgLimit" runat="server" CssClass="form-control">
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="5" Selected="True">5</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <asp:Button ID="btnFindImages" runat="server" Text="Find pictures with AI" CssClass="btn"
                        OnClick="btnFindImages_Click" OnClientClick="this.value='Working... (up to 1 minute)';" />
                    <asp:Button ID="btnResetChecked" runat="server" Text="Try skipped questions again" CssClass="btn btn-no"
                        OnClick="btnResetChecked_Click" />
                </div>

                <asp:Repeater ID="rptImages" runat="server" OnItemCommand="rptImages_ItemCommand">
                    <ItemTemplate>
                        <div class="item">
                            <img src='<%#: Eval("thumb") %>' alt="suggested picture" />
                            <div class="body">
                                <div class="text"><%#: Eval("question") %></div>
                                <div class="meta">Search: <b><%#: Eval("keyword") %></b></div>
                                <div class="meta">Credit: <%#: Eval("credit") %> &middot;
                                    <a href='<%#: Eval("page") %>' target="_blank" rel="noopener noreferrer">source page</a></div>
                                <div class="acts">
                                    <asp:Button runat="server" Text="Use this picture" CssClass="btn btn-ok" CommandName="use" CommandArgument='<%# Eval("Id") %>' />
                                    <asp:Button runat="server" Text="Reject" CssClass="btn btn-no" CommandName="reject" CommandArgument='<%# Eval("Id") %>' />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblImgNone" runat="server" CssClass="none" Text="No picture suggestions waiting for review."></asp:Label>
            </div>

            <!-- ============ 2. TYPING PARAGRAPHS ============ -->
            <div class="card" id="sec-typing">
                <h3 class="section-title">2. Typing paragraphs</h3>
                <p class="hint">
                    The AI writes new practice paragraphs for the typing pages. Read them, then press <b>Add to typing</b>.
                    (Myanmar text: test it once on the Myanmar typing page before approving a lot of them.)
                </p>
                <div class="form-row">
                    <div>
                        <label class="form-label">Language</label>
                        <asp:DropDownList ID="ddlTypLang" runat="server" CssClass="form-control">
                            <asp:ListItem Value="en">English</asp:ListItem>
                            <asp:ListItem Value="my">Myanmar</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label class="form-label">How many</label>
                        <asp:DropDownList ID="ddlTypCount" runat="server" CssClass="form-control">
                            <asp:ListItem Value="3" Selected="True">3</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label class="form-label">Topic (optional)</label>
                        <asp:TextBox ID="txtTypTopic" runat="server" CssClass="form-control wide" MaxLength="120" placeholder="e.g. rivers of Asia, the solar system"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnGenTyping" runat="server" Text="Write paragraphs with AI" CssClass="btn"
                        OnClick="btnGenTyping_Click" OnClientClick="this.value='Working... (up to 1 minute)';" />
                </div>

                <asp:Repeater ID="rptTyping" runat="server" OnItemCommand="rptTyping_ItemCommand">
                    <ItemTemplate>
                        <div class="item">
                            <div class="body">
                                <div class="meta">Language: <b><%#: Eval("lang") %></b></div>
                                <div class="text"><%#: Eval("text") %></div>
                                <div class="acts">
                                    <asp:Button runat="server" Text="Add to typing" CssClass="btn btn-ok" CommandName="approve" CommandArgument='<%# Eval("Id") %>' />
                                    <asp:Button runat="server" Text="Reject" CssClass="btn btn-no" CommandName="reject" CommandArgument='<%# Eval("Id") %>' />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblTypNone" runat="server" CssClass="none" Text="No paragraphs waiting for review."></asp:Label>
            </div>

            <!-- ============ 3. EDUCATION NEWS ============ -->
            <div class="card" id="sec-news">
                <h3 class="section-title">3. Education information page</h3>
                <p class="hint">
                    The AI searches the web (Google Search) for recent education information and writes short summaries with their sources.
                    Check them, then press <b>Publish</b> to show them on the <a href="EduNews.aspx" target="_blank">Education News</a> page.
                </p>
                <div class="form-row">
                    <div>
                        <label class="form-label">Language</label>
                        <asp:DropDownList ID="ddlNewsLang" runat="server" CssClass="form-control">
                            <asp:ListItem Value="my">Myanmar</asp:ListItem>
                            <asp:ListItem Value="en">English</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label class="form-label">How many</label>
                        <asp:DropDownList ID="ddlNewsCount" runat="server" CssClass="form-control">
                            <asp:ListItem Value="3" Selected="True">3</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label class="form-label">Focus (optional)</label>
                        <asp:TextBox ID="txtNewsFocus" runat="server" CssClass="form-control wide" MaxLength="120" placeholder="e.g. science discoveries, AI in school, study tips"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnGenNews" runat="server" Text="Search and summarize" CssClass="btn"
                        OnClick="btnGenNews_Click" OnClientClick="this.value='Working... (up to 1 minute)';" />
                </div>

                <asp:Repeater ID="rptNews" runat="server" OnItemCommand="rptNews_ItemCommand">
                    <ItemTemplate>
                        <div class="item">
                            <div class="body">
                                <b><%#: Eval("title") %></b>
                                <div class="meta">Topic: <%#: Eval("topic") %></div>
                                <div class="text"><%#: Eval("summary") %></div>
                                <div class="src">Sources: <%# Eval("sourcesHtml") %></div>
                                <div class="acts">
                                    <asp:Button runat="server" Text="Publish" CssClass="btn btn-ok" CommandName="publish" CommandArgument='<%# Eval("Id") %>' />
                                    <asp:Button runat="server" Text="Reject" CssClass="btn btn-no" CommandName="reject" CommandArgument='<%# Eval("Id") %>' />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNewsNone" runat="server" CssClass="none" Text="No items waiting for review."></asp:Label>

                <h4 class="sub">Already published</h4>
                <asp:Repeater ID="rptPublished" runat="server" OnItemCommand="rptPublished_ItemCommand">
                    <ItemTemplate>
                        <div class="item">
                            <div class="body">
                                <b><%#: Eval("title") %></b>
                                <div class="meta"><%#: Eval("date") %> &middot; <%#: Eval("topic") %></div>
                                <div class="acts">
                                    <asp:Button runat="server" Text="Remove from page" CssClass="btn btn-del" CommandName="delete" CommandArgument='<%# Eval("Id") %>'
                                        OnClientClick="return confirm('Remove this item from the Education News page?');" />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblPubNone" runat="server" CssClass="none" Text="Nothing published yet."></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
