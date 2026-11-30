<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EachOfMyanmarChar.aspx.cs" Inherits="EDUBox.EachOfMyanmarChar" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Typing Game with Virtual Keyboard</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <style>
         /* Remove all unwanted space around everything */
* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}

/* Body full screen gradient background */
body {
    background: linear-gradient(135deg, #1a2a6c, #b21f1f, #fdbb2d);
    min-height: 100vh;
    display: flex;
    flex-direction: column; /* stack header + content */
   
}

/* Remove blue link underline globally */
a {
    text-decoration: none;
    color: black;
}

/* ---------------- HEADER ---------------- */
header {
    background-color: #00712D;
    color: white;
    width: 100%;
    padding: 0; /* remove extra padding */
    margin: 0; /* remove space around header */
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
    padding: 15px 20px;
    flex-wrap: wrap;
}

.logo {
    font-size: 26px;
    font-weight: bold;
    display: flex;
    align-items: center;
    gap: 8px;
}

/* Navigation */
nav ul {
    display: flex;
    list-style: none;
}

nav ul li {
    margin-left: 20px;
    position: relative;
}

nav ul li a {
    color: white;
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

/* Mobile menu icon */
.mobile-menu {
    display: none;
    font-size: 24px;
    cursor: pointer;
}

/* ---------------- CONTAINER ---------------- */
.container {
    width: 90%;
    max-width: 900px;
    background: rgba(255, 255, 255, 0.15);
    backdrop-filter: blur(10px);
    border-radius: 20px;
     align-items: center;
    overflow: hidden;
    box-shadow: 0 10px 30px rgba(0, 0, 0, 0.3);
    margin-top: 30px; /* space below navbar */
}

/* Header inside game */
.header {
    display: flex;
    justify-content: space-around;
    align-items: center;
    padding: 20px;
    background: rgba(0, 0, 0, 0.2);
}

.header-item {
    text-align: center;
    color: white;
}

/* Buttons */
.btn {
    background: rgba(254, 255, 222, 0.2);
    color: #FEFFDE;
    border: 2px solid #FEFFDE;
    padding: 10px 20px;
    border-radius: 10px;
    font-size: 18px;
    font-weight: 600;
    cursor: pointer;
    transition: all 0.3s;
}

.btn:hover {
    background: rgba(254, 255, 222, 0.3);
    transform: translateY(-2px);
}

/* ---------------- GAME AREA ---------------- */
.game-area {
    padding: 30px;
    text-align: center;
}

.game-panel {
    width: 100%;
    height: 300px;
    background-color: rgba(255, 255, 255, 0.3);
    backdrop-filter: blur(10px);
    border-radius: 15px;
    margin: 0 auto 30px;
    display: flex;
    justify-content: center;
    align-items: center;
    position: relative;
    overflow: hidden;
    box-shadow: inset 0 0 15px rgba(0, 0, 0, 0.2);
}

.falling-character {
    position: absolute;
    top: -50px;
    font-size: 42px;
    font-weight: bold;
    color: #1a2a6c;
    text-shadow: 2px 2px 4px rgba(255, 255, 255, 0.5);
    animation: fall linear;
}

@keyframes fall {
    to {
        transform: translateY(350px);
    }
}

/* ---------------- KEYBOARD ---------------- */
 .keyboard-container {
            background: rgba(82, 115, 77, 0.85);
            padding: 20px;
            border-radius: 15px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.2);
        }
        
        .keyboard-row {
            display: flex;
            justify-content: center;
            margin-bottom: 10px;
        }
        
        .key {
            width: 50px;
            height: 50px;
            margin: 5px;
            background: rgba(254, 255, 222, 0.9);
            border-radius: 8px;
            display: flex;
            justify-content: center;
            align-items: center;
            font-weight: 600;
            box-shadow: 0 4px 0 rgba(0, 0, 0, 0.2);
            user-select: none;
            transition: all 0.1s;
        }
        
        .key-wide {
            width: 80px;
        }
        
        .key-extra-wide {
            width: 100px;
        }
        
        .key-space {
            width: 300px;
        }
        
        .key-pressed {
            background: #fdbb2d;
            transform: translateY(4px);
            box-shadow: 0 1px 0 rgba(0, 0, 0, 0.2);
        }
        
        .instructions {
            text-align: center;
            color: white;
            margin-top: 20px;
            font-size: 16px;
            line-height: 1.6;
        }

/* ---------------- TEXT ---------------- */
.instructions {
    text-align: center;
    color: white;
    margin: 20px 0 30px;
    font-size: 16px;
    line-height: 1.6;
}

/* ---------------- BACK ARROW ---------------- */


/* ---------------- RESPONSIVE ---------------- */
@media (max-width: 768px) {
    .btn {
        padding: 8px 16px;
        font-size: 16px;
    }

    .key {
        width: 35px;
        height: 45px;
        font-size: 14px;
    }

    .key-wide { width: 60px; }
    .key-extra-wide { width: 80px; }
    .key-space { width: 180px; }

    .header-container {
        flex-direction: column;
        gap: 10px;
    }
}
  .header-icons {
        display: flex;
        align-items: center;
        margin: 20px 20px;
        position:left;
    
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
           
    <center>
    <div class="container">

        <hr />
        <div class="header" style="display:flex; justify-content:space-around;">
            <div class="header-item">
                <div class="header-label">Timer</div>
                <div class="header-value">60</div>
            </div>
            <div class="header-item">
                <div class="header-label">Score</div>
                <div class="header-value">0</div>
            </div>
            <div class="header-item">
                <div class="header-label">Errors</div>
                <div class="header-value">0</div>
            </div>
            <button type="button" class="btn">Start</button>
          
        </div>
        
        <div class="game-area">
            <div class="game-panel" id="gamePanel">
                <!-- Falling characters will appear here -->
            </div>
            
            <div class="keyboard-container">
                <!-- Row 1 -->
                <div class="keyboard-row">
                    <div class="key" data-key="`">`</div>
                    <div class="key" data-key="1">1</div>
                    <div class="key" data-key="2">2</div>
                    <div class="key" data-key="3">3</div>
                    <div class="key" data-key="4">4</div>
                    <div class="key" data-key="5">5</div>
                    <div class="key" data-key="6">6</div>
                    <div class="key" data-key="7">7</div>
                    <div class="key" data-key="8">8</div>
                    <div class="key" data-key="9">9</div>
                    <div class="key" data-key="0">0</div>
                    <div class="key" data-key="-">-</div>
                    <div class="key" data-key="=">=</div>
                    <div class="key key-wide" data-key="backspace">delete</div>
                </div>
                
                <!-- Row 2 -->
                <div class="keyboard-row">
                    <div class="key key-wide" data-key="tab">tab</div>
                    <div class="key" data-key="q">ဆ</div>
                    <div class="key" data-key="w">တ</div>
                    <div class="key" data-key="e">န</div>
                    <div class="key" data-key="r">မ</div>
                    <div class="key" data-key="t">အ</div>
                    <div class="key" data-key="y">ပ</div>
                    <div class="key" data-key="u">က</div>
                    <div class="key" data-key="i">င</div>
                    <div class="key" data-key="o">သ</div>
                    <div class="key" data-key="p">စ</div>
                    <div class="key" data-key="[">ဟ</div>
                    <div class="key" data-key="]">ဩ</div>
                    <div class="key" data-key="\\">၏</div>
                </div>
                
                <!-- Row 3 -->
                <div class="keyboard-row">
                    <div class="key key-extra-wide" data-key="capslock">caps lock</div>
                    <div class="key" data-key="a">‌ေ</div>
                    <div class="key" data-key="s">ျ</div>
                    <div class="key" data-key="d">ိ</div>
                    <div class="key" data-key="f">်</div>
                    <div class="key" data-key="g">ါ</div>
                    <div class="key" data-key="h">့</div>
                    <div class="key" data-key="j">ြ</div>
                    <div class="key" data-key="k">ု</div>
                    <div class="key" data-key="l">ူ</div>
                    <div class="key" data-key=";">း</div>
                    <div class="key" data-key="'">'</div>
                    <div class="key key-extra-wide" data-key="enter">enter</div>
                </div>
                
                <!-- Row 4 -->
                <div class="keyboard-row">
                    <div class="key key-extra-wide" data-key="shift">shift</div>
                    <div class="key" data-key="z">ဖ</div>
                    <div class="key" data-key="x">ထ</div>
                    <div class="key" data-key="c">ခ</div>
                    <div class="key" data-key="v">လ</div>
                    <div class="key" data-key="b">ဘ</div>
                    <div class="key" data-key="n">ည</div>
                    <div class="key" data-key="m">ာ</div>
                    <div class="key" data-key=",">,</div>
                    <div class="key" data-key=".">.</div>
                    <div class="key" data-key="/">/</div>
                    <div class="key key-extra-wide" data-key="shift">shift</div>
                </div>
                
                <!-- Row 5 -->
                <div class="keyboard-row">
                    <div class="key" data-key="ctrl">ctrl</div>
                    <div class="key" data-key="alt">alt</div>
                    <div class="key" data-key="cmd">cmd</div>
                    <div class="key key-space" data-key=" "> </div>
                    <div class="key" data-key="cmd">cmd</div>
                    <div class="key" data-key="alt">alt</div>
                    <div class="key" data-key="ctrl">ctrl</div>
                </div>
            </div>
            
            <div class="instructions">
                <p>Type the falling characters on your keyboard. The corresponding key will highlight when pressed.</p>
                <p>Press Start to begin the game!</p>
            </div>
        </div>
    </div>
    </center>
    <script src="Scripts/myanmar-layout.js"></script>
    <script src="Scripts/typing-core.js"></script>
    <script>
    (function () {
        'use strict';

        var LAYOUT = window.MYANMAR_LAYOUT;
        var GAME_SECONDS = 60;
        // the characters that fall: only the un-shifted keys, so no Shift is needed
        var CHARS = 'ဆတနမအပကငသစဟဖထခလဘည၁၂၃၄၅၆၇၈၉၀';

        var gamePanel = document.getElementById('gamePanel');
        var keys = document.querySelectorAll('.key');
        var startBtn = document.querySelector('.header .btn');
        var timerValue = document.querySelector('.header-item:nth-child(1) .header-value');
        var scoreValue = document.querySelector('.header-item:nth-child(2) .header-value');
        var errorValue = document.querySelector('.header-item:nth-child(3) .header-value');

        var active = false, timerId = null, spawnId = null;
        var timeLeft = GAME_SECONDS, score = 0, errors = 0;
        var falling = [];                         // [{ el, ch }]
        var keyEls = {};                          // layout key -> [elements]

        // Label the on-screen keys from the real layout (the old page showed Latin digits and punctuation)
        for (var i = 0; i < keys.length; i++) {
            var dk = (keys[i].getAttribute('data-key') || '').replace(/\\\\/g, '\\');
            if (LAYOUT[dk]) {
                keys[i].textContent = LAYOUT[dk][0];
                (keyEls[dk] = keyEls[dk] || []).push(keys[i]);
            }
        }

        function render() {
            timerValue.textContent = timeLeft;
            scoreValue.textContent = score;
            errorValue.textContent = errors;
        }

        function flash(layoutKey) {
            var list = keyEls[layoutKey] || [], j;
            for (j = 0; j < list.length; j++) {
                (function (el) {
                    el.classList.add('key-pressed');
                    setTimeout(function () { el.classList.remove('key-pressed'); }, 200);
                })(list[j]);
            }
        }

        function removeFalling(item) {
            if (item.el.parentNode) { item.el.parentNode.removeChild(item.el); }
            var idx = falling.indexOf(item);
            if (idx >= 0) { falling.splice(idx, 1); }
        }

        function spawn() {
            if (!active) { return; }
            var ch = CHARS.charAt(Math.floor(Math.random() * CHARS.length));
            var el = document.createElement('div');
            el.className = 'falling-character';
            el.textContent = ch;
            el.style.left = Math.max(0, Math.random() * (gamePanel.offsetWidth - 40)) + 'px';
            el.style.animationDuration = (Math.random() * 3 + 3) + 's';
            gamePanel.appendChild(el);
            var item = { el: el, ch: ch };
            falling.push(item);
            el.addEventListener('animationend', function () {
                if (!active || falling.indexOf(item) < 0) { return; }
                removeFalling(item);          // reached the bottom: a miss
                errors++;
                render();
            });
            spawnId = setTimeout(spawn, Math.random() * 1200 + 600);   // only ONE chain, tracked so it can be cancelled
        }

        function handleChar(ch) {
            // the character lowest on screen wins if several match
            var best = null, j, top;
            for (j = 0; j < falling.length; j++) {
                if (falling[j].ch === ch) {
                    top = falling[j].el.offsetTop;
                    if (!best || top > best.top) { best = { item: falling[j], top: top }; }
                }
            }
            if (best) { removeFalling(best.item); score++; }
            else { errors++; }
            render();
        }

        function startGame() {
            if (active) { return; }
            active = true;
            timeLeft = GAME_SECONDS; score = 0; errors = 0;
            falling = [];
            gamePanel.innerHTML = '';
            render();
            startBtn.textContent = 'Stop';
            timerId = setInterval(function () {
                timeLeft--;
                render();
                if (timeLeft <= 0) { endGame(); }
            }, 1000);
            spawn();
        }

        function endGame() {
            if (!active) { return; }
            active = false;
            clearInterval(timerId);
            clearTimeout(spawnId);
            falling = [];
            gamePanel.innerHTML = '';
            startBtn.textContent = 'Start';
            setTimeout(function () { alert('Game Over!\nYour Score: ' + score + '\nErrors: ' + errors); }, 30);
        }

        // Physical keyboard.  Works with an English keyboard (mapped through the Myanmar layout)
        // and also with a real Myanmar keyboard (the browser then already gives us the Myanmar character).
        document.addEventListener('keydown', function (e) {
            if (!active || e.ctrlKey || e.altKey || e.metaKey) { return; }
            var ch = null, layoutKey = null;
            if (e.key && e.key.length === 1 && e.key.charCodeAt(0) > 127) {
                ch = e.key;
                var hit = TypingCore.findKeyForChar(ch, LAYOUT);
                layoutKey = hit ? hit.key : null;
            } else {
                ch = TypingCore.charFromKeyEvent({ code: e.code, shiftKey: false }, LAYOUT);
                layoutKey = TypingCore.CODE_TO_KEY[e.code] || null;
            }
            if (ch === null || ch === undefined) { return; }       // Shift, Tab, F-keys, arrows ...
            if (layoutKey) { flash(layoutKey); }
            handleChar(ch);
        });

        startBtn.addEventListener('click', function () { if (active) { endGame(); } else { startGame(); } });

        // Clicking the on-screen keyboard
        for (var k = 0; k < keys.length; k++) {
            (function (el) {
                var dk = (el.getAttribute('data-key') || '').replace(/\\\\/g, '\\');
                el.addEventListener('mousedown', function () {
                    el.classList.add('key-pressed');
                    if (active && LAYOUT[dk]) { handleChar(LAYOUT[dk][0]); }
                });
                el.addEventListener('mouseup', function () { el.classList.remove('key-pressed'); });
                el.addEventListener('mouseleave', function () { el.classList.remove('key-pressed'); });
            })(keys[k]);
        }

        render();
    })();

    function goBack() {
        window.history.back();
    }
    </script>

</body>
</html>