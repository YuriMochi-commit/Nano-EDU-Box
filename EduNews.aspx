<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EduNews.aspx.cs" Inherits="EDUBox.EduNews" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Education News - Nano EDU Box</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        * { box-sizing: border-box; font-family: 'Segoe UI', 'Myanmar Text', Tahoma, Geneva, Verdana, sans-serif; }
        body { margin: 0; background: #f5f5f5; color: #333; line-height: 1.7; }
        .wrap { max-width: 900px; margin: 8px auto 24px; padding: 0 16px; }
        .intro { color: #555; margin-bottom: 20px; }
        .card { background: #fff; border-radius: 12px; padding: 20px 22px; margin-bottom: 18px; box-shadow: 0 2px 8px rgba(0,0,0,.08); }
        .card h2 { margin: 0 0 6px; font-size: 20px; color: #00712D; }
        .tag { display: inline-block; background: #DDFFBC; color: #00712D; border-radius: 20px; padding: 1px 12px; font-size: 12px; margin-right: 8px; }
        .date { color: #888; font-size: 12px; }
        .summary { margin: 10px 0; font-size: 16px; }
        .src { font-size: 12px; color: #666; border-top: 1px solid #eee; padding-top: 8px; }
        .src a { color: #2563eb; }
        .none { text-align: center; color: #777; padding: 40px 0; }
        .note { font-size: 12px; color: #888; text-align: center; margin: 24px 0; }
    </style>
    <link rel="stylesheet" href="back.css" />
    <link rel="stylesheet" href="site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <div class="header-container">
                <div class="logo">
                    <i class="fas fa-cubes"></i>
                    <span>Nano EDU BOX</span>
                </div>
                <nav>
                    <div class="mobile-menu" id="mobileMenu"><i class="fas fa-bars"></i></div>
                    <ul id="navMenu">
                        <li><a href="index.aspx"><i class="fas fa-home"></i> Home</a></li>
                        <li class="dropdown">
                            <a href="#" class="dropdown-toggle"><i class="fas fa-cubes-stacked"></i> Category <i class="fas fa-chevron-down"></i></a>
                            <ul class="dropdown-menu">
                                <li><a href="index.aspx"><i class="fas fa-scroll"></i> Quiz</a></li>
                                <li><a href="Typing.aspx"><i class="fas fa-font"></i> Typing</a></li>
                                <li><a href="StateClickIntro.aspx"><i class="fas fa-map-location-dot"></i> Myanmar Map</a></li>
                                <li><a href="EduNews.aspx"><i class="fas fa-newspaper"></i> Education News</a></li>
                            </ul>
                        </li>
                        <li><a href="#"><i class="fas fa-address-card"></i> About Us</a></li>
                        <li><a href="#"><i class="fas fa-envelope"></i> Contact Us</a></li>
                        <li><a href="LoginForm.aspx"><i class="fas fa-user"></i> Admin</a></li>
                    </ul>
                </nav>
            </div>
        </header>

        <div class="header-icons">
            <a href="index.aspx" class="back-btn"><i class="fa-solid fa-arrow-left"></i> Back</a>
        </div>

        <div class="wrap">
            <p class="intro">
                လေ့လာသင်ယူရေးနဲ့ ပတ်သက်တဲ့ ခေတ်နဲ့အညီ သတင်းအချက်အလက်တွေကို AI က ရှာဖွေအကျဉ်းချုပ်ပြီး ဆရာ/ဆရာမက စစ်ဆေးထားတာတွေ ဖြစ်ပါတယ်။
            </p>

            <asp:Repeater ID="rptNews" runat="server">
                <ItemTemplate>
                    <div class="card">
                        <h2><%#: Eval("title") %></h2>
                        <div>
                            <span class="tag"><%#: Eval("topic") %></span>
                            <span class="date"><%#: Eval("date") %></span>
                        </div>
                        <div class="summary"><%#: Eval("summary") %></div>
                        <div class="src">Sources: <%# Eval("sourcesHtml") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Label ID="lblNone" runat="server" CssClass="none" Visible="false" Text="No information has been published yet. Please come back soon."></asp:Label>

            <p class="note">Summaries are written with the help of AI and checked by an admin. Please open the sources to read more.</p>
        </div>
    </form>
    <script src="site.js"></script>
</body>
</html>
