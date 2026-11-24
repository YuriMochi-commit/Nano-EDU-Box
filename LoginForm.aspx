<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginForm.aspx.cs" Inherits="EDUBox.LoginForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Admin Login - Nano EDU Box</title>
    <style>
        body { margin: 0; min-height: 100vh; display: flex; align-items: center; justify-content: center;
               background: #f5f5f5; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; }
        .card { background: #fff; width: 100%; max-width: 380px; margin: 16px; padding: 28px 26px; border-radius: 12px;
                box-shadow: 0 6px 24px rgba(0,0,0,.12); border-top: 6px solid #00712D; }
        h2 { margin: 0 0 4px; color: #00712D; }
        p.sub { margin: 0 0 18px; color: #666; font-size: 14px; }
        label { display: block; margin: 12px 0 4px; font-size: 14px; color: #333; }
        .form-control { width: 100%; box-sizing: border-box; padding: 10px 12px; border: 1px solid #bbb; border-radius: 6px; font-size: 16px; }
        .form-control:focus { outline: none; border-color: #00712D; box-shadow: 0 0 0 2px rgba(0,113,45,.2); }
        .btn { width: 100%; margin-top: 20px; padding: 11px; background: #00712D; color: #fff; border: 0; border-radius: 6px; font-size: 16px; cursor: pointer; }
        .btn:hover { background: #005a24; }
        .error { color: #b00020; margin-top: 14px; font-size: 14px; min-height: 18px; }
        .back { display: block; margin-top: 16px; text-align: center; color: #00712D; text-decoration: none; font-size: 14px; }
    </style>
</head>
<body>
    <form id="form1" runat="server" defaultbutton="btnLogin">
        <div class="card">
            <h2>Admin Login</h2>
            <p class="sub">Sign in with your Firebase admin account.</p>

            <label for="txtEmail">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" autocomplete="username" />

            <label for="txtPassword">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" autocomplete="current-password" />

            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />
            <div class="error"><asp:Label ID="lblError" runat="server" EnableViewState="false" /></div>

            <a class="back" href="index.aspx">&larr; Back to Home</a>
        </div>
    </form>
</body>
</html>
