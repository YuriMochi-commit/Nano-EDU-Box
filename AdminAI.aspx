<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminAI.aspx.cs" Inherits="EDUBox.AdminAI" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AI Assistant - Nano EDU Box</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <style>
        * { box-sizing: border-box; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; }
        body { margin: 0; background: #f2f4f8; color: #222; line-height: 1.5; }
        .top { background: #2c3e50; color: #fff; padding: 14px 24px; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; }
        .top h1 { margin: 0; font-size: 20px; }
        .top a { color: #fff; margin-left: 16px; text-decoration: none; font-size: 14px; }
        .top a:hover { text-decoration: underline; }
        .wrap { max-width: 1000px; margin: 20px auto; padding: 0 16px; }
        .card { background: #fff; border-radius: 10px; padding: 20px; margin-bottom: 22px; box-shadow: 0 2px 8px rgba(0,0,0,.08); }
        .card h2 { margin: 0 0 4px; font-size: 18px; }
        .hint { color: #666; font-size: 13px; margin: 0 0 14px; }
        .row { display: flex; flex-wrap: wrap; gap: 12px; align-items: flex-end; margin-bottom: 10px; }
        .row label { display: block; font-size: 12px; color: #555; margin-bottom: 3px; }
        select, input[type=text] { padding: 8px 10px; border: 1px solid #c8cdd6; border-radius: 6px; font-size: 14px; min-width: 120px; }
        input.wide { min-width: 280px; }
        .btn { padding: 9px 16px; border: 0; border-radius: 6px; cursor: pointer; font-size: 14px; color: #fff; background: #3b82f6; }
        .btn:hover { background: #2563eb; }
        .btn.ok { background: #16a34a; } .btn.ok:hover { background: #15803d; }
        .btn.no { background: #9ca3af; } .btn.no:hover { background: #6b7280; }
        .btn.del { background: #dc2626; } .btn.del:hover { background: #b91c1c; }
        .msg { padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }
        .msg.ok { background: #dcfce7; color: #14532d; }
        .msg.err { background: #fee2e2; color: #7f1d1d; }
        .warn { background: #fef3c7; color: #78350f; padding: 12px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }
        .item { border: 1px solid #e3e6ec; border-radius: 8px; padding: 12px; margin-top: 12px; display: flex; gap: 14px; flex-wrap: wrap; }
        .item img { width: 200px; height: auto; max-height: 160px; object-fit: cover; border-radius: 6px; background: #eee; }
        .item .body { flex: 1; min-width: 220px; }
        .item .meta { font-size: 12px; color: #666; margin: 4px 0; }
        .item .acts { margin-top: 8px; display: flex; gap: 8px; flex-wrap: wrap; }
        .item .text { white-space: pre-wrap; font-size: 15px; }
        .none { color: #888; font-size: 14px; margin-top: 12px; }
        .src { font-size: 12px; color: #555; margin-top: 6px; }
        .src a { color: #2563eb; }
        h3 { margin: 18px 0 0; font-size: 15px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="top">
            <h1>&#129302; AI Assistant (Admin)</h1>
            <div>
                <a href="AdminDashBoard.aspx">&larr; Admin Dashboard</a>
                <a href="EduNews.aspx" target="_blank">Education News page</a>
                <a href="LoginForm.aspx?logout=1">Logout</a>
            </div>
        </div>

        <div class="wrap">
            <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="msg"></asp:Label>

            <asp:Panel ID="pnlNoKey" runat="server" CssClass="warn" Visible="false">
                The Gemini API key is not set yet, so the AI buttons will not work.
                Create the file <b>secrets.config</b> next to Web.config as described in FIREBASE_SETUP.md (part 8).
            </asp:Panel>

            <!-- ============ 1. QUIZ PICTURES ============ -->
            <div class="card">
                <h2>1. Pictures for quiz questions</h2>
                <p class="hint">
                    The AI reads each question that has no picture, picks a search phrase, and finds free pictures on Wikimedia Commons.
                    Nothing is shown to students until you press <b>Use this picture</b>.
                </p>
                <div class="row">
                    <div>
                        <label>Grade</label>
                        <asp:DropDownList ID="ddlImgGrade" runat="server"></asp:DropDownList>
                    </div>
                    <div>
                        <label>Questions per run</label>
                        <asp:DropDownList ID="ddlImgLimit" runat="server">
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="5" Selected="True">5</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <asp:Button ID="btnFindImages" runat="server" Text="Find pictures with AI" CssClass="btn"
                        OnClick="btnFindImages_Click" OnClientClick="this.value='Working... (up to 1 minute)';" />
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
                                    <asp:Button runat="server" Text="Use this picture" CssClass="btn ok" CommandName="use" CommandArgument='<%# Eval("Id") %>' />
                                    <asp:Button runat="server" Text="Reject" CssClass="btn no" CommandName="reject" CommandArgument='<%# Eval("Id") %>' />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblImgNone" runat="server" CssClass="none" Text="No picture suggestions waiting for review."></asp:Label>
            </div>

            <!-- ============ 2. TYPING PARAGRAPHS ============ -->
            <div class="card">
                <h2>2. Typing paragraphs</h2>
                <p class="hint">
                    The AI writes new practice paragraphs for the typing pages. Read them, then press <b>Add to typing</b>.
                    (Myanmar text: test it once on the Myanmar typing page before approving a lot of them.)
                </p>
                <div class="row">
                    <div>
                        <label>Language</label>
                        <asp:DropDownList ID="ddlTypLang" runat="server">
                            <asp:ListItem Value="en">English</asp:ListItem>
                            <asp:ListItem Value="my">Myanmar</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label>How many</label>
                        <asp:DropDownList ID="ddlTypCount" runat="server">
                            <asp:ListItem Value="3" Selected="True">3</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label>Topic (optional)</label>
                        <asp:TextBox ID="txtTypTopic" runat="server" CssClass="wide" MaxLength="120" placeholder="e.g. rivers of Asia, the solar system"></asp:TextBox>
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
                                    <asp:Button runat="server" Text="Add to typing" CssClass="btn ok" CommandName="approve" CommandArgument='<%# Eval("Id") %>' />
                                    <asp:Button runat="server" Text="Reject" CssClass="btn no" CommandName="reject" CommandArgument='<%# Eval("Id") %>' />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblTypNone" runat="server" CssClass="none" Text="No paragraphs waiting for review."></asp:Label>
            </div>

            <!-- ============ 3. EDUCATION NEWS ============ -->
            <div class="card">
                <h2>3. Education information page</h2>
                <p class="hint">
                    The AI searches the web (Google Search) for recent education information and writes short summaries with their sources.
                    Check them, then press <b>Publish</b> to show them on the <a href="EduNews.aspx" target="_blank">Education News</a> page.
                </p>
                <div class="row">
                    <div>
                        <label>Language</label>
                        <asp:DropDownList ID="ddlNewsLang" runat="server">
                            <asp:ListItem Value="my">Myanmar</asp:ListItem>
                            <asp:ListItem Value="en">English</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label>How many</label>
                        <asp:DropDownList ID="ddlNewsCount" runat="server">
                            <asp:ListItem Value="3" Selected="True">3</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label>Focus (optional)</label>
                        <asp:TextBox ID="txtNewsFocus" runat="server" CssClass="wide" MaxLength="120" placeholder="e.g. science discoveries, AI in school, study tips"></asp:TextBox>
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
                                    <asp:Button runat="server" Text="Publish" CssClass="btn ok" CommandName="publish" CommandArgument='<%# Eval("Id") %>' />
                                    <asp:Button runat="server" Text="Reject" CssClass="btn no" CommandName="reject" CommandArgument='<%# Eval("Id") %>' />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNewsNone" runat="server" CssClass="none" Text="No items waiting for review."></asp:Label>

                <h3>Already published</h3>
                <asp:Repeater ID="rptPublished" runat="server" OnItemCommand="rptPublished_ItemCommand">
                    <ItemTemplate>
                        <div class="item">
                            <div class="body">
                                <b><%#: Eval("title") %></b>
                                <div class="meta"><%#: Eval("date") %> &middot; <%#: Eval("topic") %></div>
                                <div class="acts">
                                    <asp:Button runat="server" Text="Remove from page" CssClass="btn del" CommandName="delete" CommandArgument='<%# Eval("Id") %>'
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
