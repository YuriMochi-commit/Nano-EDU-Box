<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CharTyping.aspx.cs" Inherits="EDUBox.CharTyping" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Character Typing Game</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />

   <style>
    a {
        text-decoration: none;
        color: black;
    }

    body {
        font-family: Arial, sans-serif;
        background: linear-gradient(to bottom, #91C788, #52734D);
        margin: 0;
      
        color: #333;
        min-height: 100vh;
    }

    .container {
        width: 90%;
        max-width: 900px;
        margin: 0 auto;
        background-color: #FEFFDE;
        border-radius: 10px;
        overflow: hidden;
        box-shadow: 0 0 20px rgba(0,0,0,0.3);
    }

    /* Header */
    header {
        background-color: #00712D;
        color: white;
        padding: 0 20px;
        box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        position: sticky;
        top: 0;
        z-index: 100;
    }

    .header-container {
        display: flex;
        justify-content: space-between;
        align-items: center;
        max-width: 1200px;
        margin: 0 auto;
        padding: 15px 0;
        flex-wrap: wrap;
    }

    .logo {
        font-size: 26px;
        font-weight: bold;
        display: flex;
        align-items: center;
    }

    nav ul {
        display: flex;
        list-style: none;
        margin: 0;
        padding: 0;
    }

    nav ul li {
        margin-left: 20px;
        position: relative;
    }

     .TypoHeader {
            width: 100%;
            height: 100px;
            background-color: #52734D;
            display: table;
            text-align: center;
        }
        
        .header-cell {
            display: table-cell;
            vertical-align: middle;
            padding: 0 15px;
        }

    nav ul li a {
        color: white;
        text-decoration: none;
        font-weight: 500;
        transition: 0.3s;
        padding: 8px 12px;
        border-radius: 4px;
        display: flex;
        align-items: center;
    }

    nav ul li a:hover {
        background-color: rgba(255, 255, 255, 0.1);
    }

    .dropdown-menu {
        display: none;
        position: absolute;
        top: 100%;
        left: 0;
        background-color: #00712D;
        min-width: 180px;
        box-shadow: 0 8px 16px rgba(0,0,0,0.2);
        border-radius: 4px;
        z-index: 1000;
    }

    .dropdown:hover .dropdown-menu {
        display: block;
    }

    .mobile-menu {
        display: none;
        font-size: 24px;
        cursor: pointer;
    }

    /* Game Panel */
    .gamePanel {
        width: 100%;
        height: 400px;
        margin: 20px auto;
        background-color: rgba(255, 255, 255, 0.3);
        border: 2px solid #DDDDDD;
        border-radius: 10px;
        position: relative;
        overflow: hidden;
        background-image: url('IMG/bg1.png');
        background-size: cover;
    }

    .balloon {
        position: absolute;
        width: 70px;
        height: 90px;
        background-image: url('IMG/balloon.png');
        background-size: contain;
        background-repeat: no-repeat;
        display: flex;
        justify-content: center;
        align-items: center;
        font-size: 24px;
        font-weight: 700;
        color: #FEFFDE;
        bottom: -100px;
    }

    .score-popup { position: absolute; color: #FEFFDE; font-weight: 700; font-size: 22px; pointer-events: none; }

    .ImagePanel {
        text-align: center;
        margin: 20px 0;
        padding: 10px;
    }

    .char-image {
        width: 100%;
        max-width: 700px;
        height: auto;
        border: 2px solid #52734D;
        border-radius: 10px;
        box-shadow: 0 5px 15px rgba(0,0,0,0.1);
    }

    .instructions {
        background-color: #DDFFBC;
        padding: 20px;
        margin: 20px;
        border-radius: 10px;
        border: 1px solid #91C788;
    }

    .instructions h2 {
        color: #52734D;
        text-align: center;
    }

    /* Responsive Styles */
    @media (max-width: 768px) {
        .header-container {
            flex-direction: column;
            align-items: flex-start;
        }

        nav ul {
            flex-direction: column;
            width: 100%;
            display: none;
        }

        nav ul.active {
            display: flex;
        }

        nav ul li {
            margin: 10px 0;
        }

        .mobile-menu {
            display: block;
            color: white;
        }

        .container {
            width: 95%;
        }

        .gamePanel {
            height: 300px;
        }

        .balloon {
            width: 60px;
            height: 80px;
            font-size: 20px;
        }

        .instructions {
            font-size: 14px;
        }
    }
      .close {
            width: 120px;
            height: 40px;
            background-color: transparent;
            color: #FEFFDE;
            font-size: 24px;
            font-weight: 600;
            border: 2px solid #FEFFDE;
            border-radius: 5px;
            cursor: pointer;
            transition: all 0.3s;
        }
        
        .close:hover {
            background-color: rgba(255, 255, 255, 0.2);
            transform: scale(1.05);
        }
        .header-icons {
        display: flex;
        align-items: center;
        margin: 20px 20px;
    
}

        .back-btn {
            color: white;
            font-size: 30px;
            text-decoration: none;
            transition: transform 0.2s, opacity 0.2s;
        }

        .back-btn:hover {
            transform: scale(1.1);
            opacity: 0.9;
        }
</style>

<script>
    // Mobile menu toggle
    document.addEventListener("DOMContentLoaded", function () {
        const mobileMenu = document.getElementById("mobileMenu");
        const navMenu = document.getElementById("navMenu");

        mobileMenu.addEventListener("click", function () {
            navMenu.classList.toggle("active");
        });
    });
    function goBack() {
        window.history.back();
    }

</script>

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
                    <div class="mobile-menu" id="mobileMenu">
                        <i class="fas fa-bars"></i>
                    </div>
                    <ul id="navMenu">
                        <li><a href="index.aspx"><i class="fas fa-home"></i> Home</a></li>
                        <li class="dropdown">
                            <a href="#" class="dropdown-toggle">
                                <i class="fas fa-cubes-stacked"></i> Category
                                <i class="fas fa-chevron-down"></i>
                            </a>
                            <ul class="dropdown-menu">
                                 <li><a href="index.aspx"><i class="fas fa-scroll"></i> Quiz</a></li>
                                <li><a href="Typing.aspx"><i class="fas fa-font"></i> Typing</a></li>
                                <!-- Add more <li> items as needed -->
                            </ul>
                        </li>
                        <li><a href="#"><i class="fas fa-address-card"></i> About Us</a></li>
                        <li><a href="#"><i class="fas fa-envelope"></i> Contact Us</a></li>
                     
                    </ul>
                </nav>
            </div>
        </header>
   
        <div class="header-icons">
                    <a href="index.aspx" class="back-btn" onclick="goBack(); return false;">
                        <i class="fa-solid fa-circle-left"></i>
                    </a>
              </div>
           

        <div class="container">
            
            <div class="TypoHeader">
                <div class="header-cell">
                    <asp:Label CssClass="close" ID="lblTimer1" runat="server" Text="Timer: 60s"></asp:Label>
                </div>
                <div class="header-cell">
                    <asp:Label CssClass="close" ID="lblScore" runat="server" Text="Score: 0"></asp:Label>
                </div>
                <div class="header-cell">
                    <asp:Label CssClass="close" ID="lblError" runat="server" Text="Errors: 0"></asp:Label>
                </div>
                <div class="header-cell">
                    <button type="button" class="close" id="btnStart">Start</button>
                </div>
                <div class="header-cell">
                    <button type="button" class="close" id="btnStop">Stop</button>
                </div>
            </div>
            
            <div class="gamePanel" id="gamePanel">
             
                <div class="cloud" style="top: 50px; left: 100px;"></div>
                <div class="cloud" style="top: 150px; left: 600px;"></div>
                <div class="cloud" style="top: 300px; left: 300px;"></div>
            </div>
            
           

          
            <div class="instructions">
                <h2>How to Play</h2>
                <p>1. Click the Start button to begin the game.</p>
                <p>2. Type the characters shown on the balloons before they fly away.</p>
                <p>3. Each correct character typed will increase your score.</p>
                <p>4. Each mistake will increase your error count.</p>
                <p>5. Try to get the highest score before time runs out!</p>
            </div>
        </div>
    </form>

    <script type="text/javascript">
    (function () {
        'use strict';

        var LETTERS = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
        var GAME_SECONDS = 60;
        var MAX_BALLOONS = 6;

        var panel = document.getElementById('gamePanel');
        var lblTimer = document.getElementById('lblTimer1');
        var lblScore = document.getElementById('lblScore');
        var lblError = document.getElementById('lblError');
        var btnStart = document.getElementById('btnStart');
        var btnStop = document.getElementById('btnStop');

        var game = { playing: false, timeLeft: GAME_SECONDS, score: 0, errors: 0, speed: 1,
                     balloons: [], timerId: null, moveId: null, spawnId: null };

        function updateUI() {
            lblTimer.textContent = 'Timer: ' + game.timeLeft + 's';
            lblScore.textContent = 'Score: ' + game.score;
            lblError.textContent = 'Errors: ' + game.errors;
        }

        function clearBalloons() {
            for (var i = 0; i < game.balloons.length; i++) {
                if (game.balloons[i].el.parentNode) { game.balloons[i].el.parentNode.removeChild(game.balloons[i].el); }
            }
            game.balloons = [];
        }

        function pickLetter() {
            // avoid showing two balloons with the same letter (the key press would be ambiguous)
            var used = {}, i, free = [];
            for (i = 0; i < game.balloons.length; i++) { used[game.balloons[i].ch] = true; }
            for (i = 0; i < LETTERS.length; i++) { if (!used[LETTERS.charAt(i)]) { free.push(LETTERS.charAt(i)); } }
            return free[Math.floor(Math.random() * free.length)];
        }

        function spawnBalloon() {
            if (!game.playing || game.balloons.length >= MAX_BALLOONS) { return; }
            var ch = pickLetter();
            var el = document.createElement('div');
            el.className = 'balloon';
            el.textContent = ch;
            el.style.left = (5 + Math.random() * 80) + '%';
            el.style.bottom = '0px';
            panel.appendChild(el);
            game.balloons.push({ el: el, ch: ch, bottom: 0, speed: 0.6 + Math.random() * 0.6 });
        }

        function moveBalloons() {
            if (!game.playing) { return; }
            var h = panel.offsetHeight, i, b;
            for (i = game.balloons.length - 1; i >= 0; i--) {
                b = game.balloons[i];
                b.bottom += b.speed * game.speed;
                b.el.style.bottom = b.bottom + 'px';
                if (b.bottom + 90 >= h) {                       // escaped through the top
                    panel.removeChild(b.el);
                    game.balloons.splice(i, 1);
                    game.errors++;
                    updateUI();
                }
            }
            game.speed += 0.0005;                              // gets gradually faster
        }

        function popup(left, bottom) {
            var p = document.createElement('div');
            p.className = 'score-popup';
            p.textContent = '+1';
            p.style.left = left;
            p.style.bottom = bottom + 'px';
            panel.appendChild(p);
            setTimeout(function () { if (p.parentNode) { p.parentNode.removeChild(p); } }, 700);
        }

        function shake() {
            panel.style.transform = 'translateX(8px)';
            setTimeout(function () { panel.style.transform = 'translateX(-8px)'; }, 70);
            setTimeout(function () { panel.style.transform = 'translateX(0)'; }, 140);
        }

        function typeLetter(ch) {
            var best = -1, i;
            for (i = 0; i < game.balloons.length; i++) {          // pop the highest matching balloon
                if (game.balloons[i].ch === ch && (best < 0 || game.balloons[i].bottom > game.balloons[best].bottom)) { best = i; }
            }
            if (best >= 0) {
                var b = game.balloons[best];
                game.score++;
                popup(b.el.style.left, b.bottom);
                panel.removeChild(b.el);
                game.balloons.splice(best, 1);
            } else {
                game.errors++;
                shake();
            }
            updateUI();
        }

        function startGame() {
            if (game.playing) { return; }
            game.playing = true;
            game.timeLeft = GAME_SECONDS; game.score = 0; game.errors = 0; game.speed = 1;
            clearBalloons();
            updateUI();
            btnStart.disabled = true;
            game.timerId = setInterval(function () {
                game.timeLeft--;
                updateUI();
                if (game.timeLeft <= 0) { stopGame(); }
            }, 1000);
            game.moveId = setInterval(moveBalloons, 30);
            game.spawnId = setInterval(spawnBalloon, 1100);
            spawnBalloon();
        }

        function stopGame() {
            if (!game.playing) { return; }
            game.playing = false;
            clearInterval(game.timerId); clearInterval(game.moveId); clearInterval(game.spawnId);
            clearBalloons();
            btnStart.disabled = false;
            updateUI();
            // let the screen repaint before the blocking alert
            setTimeout(function () { alert('Game Over!\nYour final score: ' + game.score + '\nErrors: ' + game.errors); }, 30);
        }

        btnStart.addEventListener('click', startGame);
        btnStop.addEventListener('click', stopGame);

        document.addEventListener('keydown', function (e) {
            if (!game.playing || e.ctrlKey || e.altKey || e.metaKey) { return; }
            if (!e.key || e.key.length !== 1) { return; }          // ignore Shift, Tab, arrows ...
            var ch = e.key.toUpperCase();
            if (LETTERS.indexOf(ch) < 0) { return; }
            typeLetter(ch);
        });

        updateUI();
    })();
    </script>
</body>
</html>