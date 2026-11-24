<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SentenceType.aspx.cs" Inherits="EDUBox.SentenceType" %>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8"/>
    <title>Typing Game</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />

    <style>
            a{
            text-decoration:none;
            color: black;
        }
        body {
           
            color: #70ff70; /* green text */
            font-family: monospace, Courier New, Courier  font-family: Arial, sans-serif;
           
           
            background-image:url('IMG/Bg2.png');
            background-repeat: no-repeat;
            background-attachment: fixed;
            background-size: 100% 100%;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            min-height: 100vh;
            margin: 0;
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

       
        #textDisplay {
            background-color: rgba(255, 255, 255, 0.9);
            white-space: pre-wrap;
            font-size: 20px;
            line-height: 1.4;
            max-width: 800px;
            border: 1px solid #333;

            padding: 10px;
            margin-bottom: 20px;
            min-height: 200px;
        }
       
        .word {
            color: #0077b6; /* green */
        }

        .correct {
            color: #31572c; /* green */
            font-weight:600;
        }

        .current {
            background-color: #444;
            color: cyan;
            font-weight: bold;
            text-decoration: underline;
        }

        .wrong {
            color: red;
        }

       .score {
            margin-bottom:100px;
            font-size: 18px;
            color: #31572c;
            text-align: center;
           
            width: 800px;
            max-width: 100%;
        }
       .scoreContainer{
           display:flex;
           flex-direction:row;
           justify-content:flex-start;
       }

        #inputArea {
            width: 800px;
            font-size: 20px;
            padding: 5px;
            border: none;
            outline: none;
            background: #90a955;
            color:black;
            color: #70ff70;
            border-bottom: 2px solid #70ff70;
            display: block;
            margin: 0 auto; /* Center the input */
        } 

        /* Custom alert box styles */
.custom-alert {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    background-color: #1a1a1a;
    border: 2px solid #70ff70;
    padding: 30px;
    border-radius: 10px;
    text-align: center;
    max-width: 400px;
    box-shadow: 0 0 20px rgba(112, 255, 112, 0.3);
    z-index: 1000;
}

.custom-alert-message {
    color: #70ff70;
    font-size: 18px;
    margin-bottom: 20px;
    line-height: 1.5;
    white-space: pre-line;
}

.custom-alert-button {
    background-color: #70ff70;
    color: black;
    border: none;
    padding: 10px 20px;
    border-radius: 5px;
    cursor: pointer;
    font-size: 16px;
    font-weight: bold;
}

.custom-alert-button:hover {
    background-color: #50cc50;
}

.overlay {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0, 0, 0, 0.7);
    z-index: 999;
}

.statsContainer {
    display: flex;
    justify-content: center;
    gap: 15px;
    margin-bottom: 20px;
    flex-wrap: wrap;
}

.statBox {
    background-color: rgba(49, 87, 44, 0.8);
    border: 1px solid #70ff70;
    border-radius: 8px;
    padding: 15px;
    min-width: 100px;
    text-align: center;
}

.statLabel {
    color: #70ff70;
    font-size: 14px;
    margin-bottom: 5px;
    font-weight: bold;
}

.statValue {
    color: cyan;
    font-size: 20px;
    font-weight: bold;
}


  .header-icons {
                display: flex;
                align-items: center;
                margin: 20px 20px;
                position:left;
                 margin-bottom:150px;
    
        }

        .back-btn {
            color:  #00712D;
            font-size: 30px;
            text-decoration: none;
            transition: transform 0.2s, opacity 0.2s;
        }

        .back-btn:hover {
            transform: scale(1.1);
            opacity: 0.9;
        }
    </style>
</head>
<body>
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
    <center >
   <div class="statsContainer"> 
       <div style="border: solid 2px green; padding:2px; width:95px; border-radius:10%; background-color:rgba(49, 87, 44, 0.8);;">
           <button type="button" id="startBtn" style="padding:2px ; outline:none; border:none; background-color: #ffff;border-radius:30px; width:100%;">Start</button>
            <div id="countdown" style="font-size: 2em; font-weight: bold; color: cyan; align-items:center;"></div>

       </div>
    <div class="statBox">
        <div class="statLabel">Word Count</div>
        <div class="statValue"><span id="currentWord">0</span>/<span id="totalWords">0</span></div>
    </div>
    <div class="statBox">
        <div class="statLabel">Time</div>
        <div class="statValue" id="timeDisplay">0s</div>
    </div>
    <div class="statBox">
        <div class="statLabel">WPM</div>
        <div class="statValue" id="wpmDisplay">0</div>
    </div>
  <div class="statBox">
        <div class="statLabel">Score</div>
        <div class="statValue" id="scoreValue">0</div>
    </div> 
    <div class="statBox">
        <div class="statLabel">Accuracy</div>
        <div class="statValue" id="accuracyDisplay">100%</div>
    </div>
</div>

<div id="textDisplay" runat="server">
    <asp:Literal ID="myLiteralControl" runat="server"></asp:Literal>
</div>

<input type="text" id="inputArea" autocomplete="off" autocorrect="off" autocapitalize="off" spellcheck="false" placeholder="Press Start, then type here..."/>
</center>

   <script src="Scripts/typing-core.js"></script>
   <script>
   (function () {
       'use strict';

       var textDisplay = document.getElementById('<%= textDisplay.ClientID %>');
       var inputArea = document.getElementById('inputArea');
       var startBtn = document.getElementById('startBtn');
       var countdownEl = document.getElementById('countdown');

       // The server writes the paragraph into the div; split it into words.
       var words = (textDisplay.textContent || '').split(/\s+/).filter(function (w) { return w.length > 0; });
       var session = new TypingCore.WordSession(words);

       var startedAt = 0;      // timestamp when typing really began (after the countdown)
       var tickId = null;
       var running = false;

       function $(id) { return document.getElementById(id); }

       function renderText() {
           textDisplay.innerHTML = '';
           for (var i = 0; i < words.length; i++) {
               var span = document.createElement('span');
               span.className = 'word' + (i === 0 ? ' current' : '');
               span.textContent = words[i] + (i !== words.length - 1 ? ' ' : '');
               textDisplay.appendChild(span);
           }
       }

       function elapsedMs() { return startedAt ? (Date.now() - startedAt) : 0; }

       function durationText(ms) {
           var total = Math.floor(ms / 1000), m = Math.floor(total / 60), s = total % 60;
           return m > 0 ? m + 'm ' + s + 's' : s + 's';
       }

       function updateStats() {
           var ms = elapsedMs();
           $('totalWords').textContent = words.length;
           $('currentWord').textContent = session.index;
           $('timeDisplay').textContent = durationText(ms);
           $('wpmDisplay').textContent = TypingCore.calcWpm(session.correctChars, ms);
           $('scoreValue').textContent = session.score;
           $('accuracyDisplay').textContent = session.accuracy() + '%';
       }

       function finish() {
           running = false;
           clearInterval(tickId);
           updateStats();
           inputArea.disabled = true;

           var box = document.createElement('div');
           box.style.cssText = 'margin:15px auto;padding:15px;max-width:420px;border:2px solid #31572c;border-radius:10px;background:#fff;font-size:18px;';
           box.innerHTML = '<b>Congratulations!</b><br/>Score: ' + session.score +
               ' points<br/>Time: ' + durationText(elapsedMs()) +
               '<br/>WPM: ' + TypingCore.calcWpm(session.correctChars, elapsedMs()) +
               '<br/>Accuracy: ' + session.accuracy() + '%<br/><br/>';
           var again = document.createElement('button');
           again.type = 'button';
           again.textContent = 'Try another text';
           again.onclick = function () { window.location.reload(); };
           box.appendChild(again);
           inputArea.parentNode.insertBefore(box, inputArea.nextSibling);
       }

       function beginTyping() {
           running = true;
           startedAt = Date.now();
           inputArea.disabled = false;
           inputArea.value = '';
           inputArea.focus();
           // The clock is derived from Date.now(), so a slow tab can't make the timer drift.
           tickId = setInterval(updateStats, 250);
       }

       startBtn.addEventListener('click', function (ev) {
           if (ev && ev.preventDefault) { ev.preventDefault(); }
           if (running || startedAt) { return; }            // only one run per page load
           startBtn.disabled = true;
           var n = 3;
           countdownEl.textContent = n;
           var id = setInterval(function () {
               n--;
               if (n > 0) { countdownEl.textContent = n; return; }
               clearInterval(id);
               countdownEl.textContent = 'Go!';
               beginTyping();
               setTimeout(function () { countdownEl.textContent = ''; }, 1000);
           }, 1000);
       });

       inputArea.addEventListener('input', function () {
           if (!running) { this.value = ''; return; }
           var spans = textDisplay.querySelectorAll('.word');
           var idx = session.index;
           var res = session.input(this.value);

           if (res.event === 'typing') {
               if (res.prefixOk) { spans[idx].classList.remove('wrong'); } else { spans[idx].classList.add('wrong'); }
           } else if (res.event === 'wrong') {
               spans[idx].classList.add('wrong');
           } else if (res.event === 'correct' || res.event === 'done') {
               spans[idx].classList.remove('current', 'wrong');
               spans[idx].classList.add('correct');
               if (res.event === 'correct') { spans[session.index].classList.add('current'); }
           }
           if (res.clear) { this.value = ''; }
           updateStats();
           if (res.event === 'done') { finish(); }
       });

       // Enter works like Space (submits the word)
       inputArea.addEventListener('keydown', function (e) {
           if (e.key === 'Enter') { e.preventDefault(); if (this.value.length) { this.value += ' '; this.dispatchEvent(new Event('input')); } }
       });
       // No pasting the answer
       inputArea.addEventListener('paste', function (e) { e.preventDefault(); });

       window.onload = function () {
           renderText();
           updateStats();
           inputArea.disabled = true;      // enabled after the countdown
       };
   })();

   function goBack() {
       window.history.back();
   }
   </script>


</body>
</html>
>