<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyanCharTypo.aspx.cs" Inherits="EDUBox.MyanCharTypo" %>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Myanmar Typing Practice</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />

    <style>
        * { 
            margin: 0; 
            padding: 0; 
            box-sizing: border-box; 
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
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

        
        body {  
            background-image: url('IMG/bg3.jpg');
            background-repeat: no-repeat;
            background-attachment: fixed;
            background-size: cover; 
            color: #d4d4d4; 
            min-height: 100vh; 
          
            flex-direction: column; 
            align-items: center; 
 
        }
        
        .container { 
            width: 100%; 
            max-width: 1000px; 
            background: rgba(255, 255, 255, 0.6); 
            border-radius: 8px; 
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.5); 
            overflow: hidden; 
            margin-top: 20px; 
            
        }
        
        .typing-area { 
            padding: 20px; 
            border-bottom: 1px solid #3e3e42; 
        }
        
        .text-display { 
            background: #1e1e1e; 
            border: 1px solid #3e3e42; 
            border-radius: 4px; 
            padding: 15px; 
            min-height: 150px; 
            margin-bottom: 20px; 
            font-size: 20px; 
            line-height: 1.6; 
            color: #ce9178; 
            overflow-y: auto; 
            max-height: 200px; 
        }
        
        .input-area { 
            display: flex; 
            gap: 10px; 
        }
        
        #typing-input { 
            flex: 1; 
            padding: 12px 15px; 
            background: #1e1e1e; 
            border: 1px solid #007acc; 
            border-radius: 4px; 
            color: #d4d4d4; 
            font-size: 18px; 
            outline: none; 
        }
        
        #typing-input:focus { 
            box-shadow: 0 0 0 2px rgba(0, 122, 204, 0.5); 
        }
        a{
            text-decoration:none;
        }
        
        .btn { 
            padding: 12px 20px; 
            background: #0e639c; 
            color: white; 
            border: none; 
            border-radius: 4px; 
            cursor: pointer; 
            font-weight: bold; 
            transition: background 0.2s; 
        }
        
        .btn:hover { 
            background: #1177bb; 
        }
        
        .virtual-keyboard { 
            padding: 20px; 
            background: #2d2d30; 
        }
        
        .keyboard-title { 
            color: #569cd6; 
            margin-bottom: 15px; 
            text-align: center; 
            font-size: 18px; 
        }
        
        .keyboard-row { 
            display: flex; 
            justify-content: center; 
            margin-bottom: 8px; 
            gap: 6px; 
        }
        
        .key { 
            width: 50px; 
            height: 50px; 
            display: flex; 
            align-items: center; 
            justify-content: center; 
            background: #3c3c3c; 
            border: 1px solid #5a5a5a; 
            border-radius: 4px; 
            color: #d4d4d4; 
            font-size: 18px; 
            cursor: pointer; 
            transition: all 0.2s; 
            user-select: none; 
        }
        
        .key:hover { 
            background: #4a4a4a; 
            border-color: #7a7a7a; 
        }
        
        .key:active { 
            background: #007acc; 
            transform: translateY(2px); 
        }
        
        .key-highlight { 
            background: #4ec9b0; 
            color: #1e1e1e; 
            border-color: #4ec9b0; 
            box-shadow: 0 0 10px rgba(78, 201, 176, 0.5); 
            font-weight: bold; 
        }
        
        .key-wide { 
            width: 80px; 
        }
        
        .key-extra-wide { 
            width: 120px; 
        }
        
        .key-space { 
            width: 250px; 
        }
        
        .stats { 
            display: flex; 
            justify-content: space-around; 
            padding: 15px 20px; 
            background: #2d2d30; 
            border-top: 1px solid #3e3e42; 
        }
        
        .stat-box { 
            text-align: center; 
        }
        
        .stat-value { 
            font-size: 24px; 
            color: #569cd6; 
            font-weight: bold; 
        }
        
        .stat-label { 
            font-size: 14px; 
            color: #9cdcfe; 
        }
        
        footer { 
            margin-top: 20px; 
            text-align: center; 
            color: #858585; 
            font-size: 14px; 
        }
        
        .highlight { 
            background: rgba(86, 156, 214, 0.2); 
            border-radius: 2px; 
        }
        
        .correct { 
            color: #608b4e; 
        }
        
        .incorrect { 
            color: #f44747; 
            text-decoration: underline; 
        }
        
        .instructions { 
            background: #2d2d30; 
            padding: 15px 20px; 
            margin-top: 20px; 
            border-radius: 8px; 
            max-width: 1000px; 
        }
        
        .instructions h3 { 
            color: #569cd6; 
            margin-bottom: 10px; 
        }
        
        .instructions p { 
            margin-bottom: 10px; 
            line-height: 1.5; 
        }
          .back-arrow {
    position: fixed;   /* stays in the corner */
    top: 5px;         /* distance from top */
    left: 20px;        /* distance from left */
    font-size: 80px;
    font-weight: 700;
    color: #91C788;
    text-decoration: none;
    cursor: pointer;
    z-index: 1000;     /* ensures it stays above other elements */
}

.back-arrow:hover {
    color: #DDFFBC;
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
        <div class="typing-area">
            <div class="text-display" id="text-display">
                <!-- Your ASP.NET literal control would go here -->
                <asp:Literal ID="myLiteralControl" runat="server"></asp:Literal>
            </div>
            <div class="input-area">
                <input type="text" id="typing-input" autocomplete="off" autocorrect="off" autocapitalize="off" spellcheck="false" lang="my" placeholder="Start typing here...">
                <button type="button" class="btn" id="reset-btn">Reset</button>
                <button type="button" class="btn" id="new-text-btn">New text</button>
            </div>
            <label class="layout-toggle" style="display:block;margin-top:10px;color:#d4d4d4;font-size:14px;">
                <input type="checkbox" id="layout-mode" checked />
                Myanmar keyboard mode (type Myanmar letters with a normal English keyboard)
            </label>
            <div id="result" style="display:none;margin-top:15px;padding:12px 15px;border-radius:6px;background:#1e1e1e;border:1px solid #4ec9b0;color:#d4d4d4;font-size:18px;"></div>
        </div>

        <div class="virtual-keyboard">
            <h3 class="keyboard-title">Myanmar Virtual Keyboard</h3>
            <div id="keyboard"></div>
        </div>

        <div class="stats">
            <div class="stat-box"><div class="stat-value" id="wpm">0</div><div class="stat-label">WPM</div></div>
            <div class="stat-box"><div class="stat-value" id="accuracy">100%</div><div class="stat-label">Accuracy</div></div>
            <div class="stat-box"><div class="stat-value" id="time">02:00</div><div class="stat-label">Time</div></div>
        </div>
    </div>

    <div class="instructions">
        <h3>How to Use</h3>
        <p>1. The next character to type will be highlighted in the text</p>
        <p>2. The corresponding key on the virtual keyboard will be highlighted with a different color</p>
        <p>3. Type the character using your keyboard or click on the virtual keyboard</p>
        <p>4. Correct characters will turn green, incorrect characters will turn red</p>
    </div>

     </center>
    <script src="Scripts/myanmar-layout.js"></script>
    <script src="Scripts/typing-core.js"></script>
    <script>
    (function () {
        'use strict';

        var TIME_LIMIT = 120;                         // seconds
        var LAYOUT = window.MYANMAR_LAYOUT;
        var display = document.getElementById('text-display');
        var input = document.getElementById('typing-input');
        var resetBtn = document.getElementById('reset-btn');
        var newTextBtn = document.getElementById('new-text-btn');
        var layoutBox = document.getElementById('layout-mode');
        var resultBox = document.getElementById('result');
        var wpmEl = document.getElementById('wpm');
        var accEl = document.getElementById('accuracy');
        var timeEl = document.getElementById('time');

        // Text from the server, whitespace tidied so the user is never asked to type a stray newline
        var target = (display.textContent || '').replace(/\s+/g, ' ').replace(/^ | $/g, '');
        var tracker = new TypingCore.CharTracker(target);
        var startedAt = 0, tickId = null, finished = false;

        var keyboard = TypingCore.renderKeyboard(document.getElementById('keyboard'), LAYOUT, {
            onChar: function (ch) { insertAtCaret(ch); },
            onBackspace: function () { input.value = input.value.slice(0, -1); onInput(); input.focus(); }
        });

        function elapsedMs() { return startedAt ? Date.now() - startedAt : 0; }

        function insertAtCaret(ch) {
            if (finished) { return; }
            var v = input.value, s = input.selectionStart, e = input.selectionEnd;
            if (typeof s !== 'number') { s = e = v.length; }
            input.value = v.slice(0, s) + ch + v.slice(e);
            try { input.setSelectionRange(s + ch.length, s + ch.length); } catch (x) { }
            onInput();
            input.focus();
        }

        function render(typed) {
            var frag = document.createDocumentFragment(), i, span, cls;
            for (i = 0; i < target.length; i++) {
                span = document.createElement('span');
                span.textContent = target.charAt(i);
                if (i < typed.length) { cls = typed.charAt(i) === target.charAt(i) ? 'correct' : 'incorrect'; }
                else if (i === typed.length) { cls = 'highlight'; }
                else { cls = ''; }
                if (cls) { span.className = cls; }
                frag.appendChild(span);
            }
            display.innerHTML = '';
            display.appendChild(frag);
        }

        function updateStats(snap) {
            var ms = elapsedMs();
            wpmEl.textContent = TypingCore.calcWpm(snap.correctInPlace, ms);
            accEl.textContent = snap.accuracy + '%';
            timeEl.textContent = TypingCore.formatClock(startedAt ? TIME_LIMIT - ms / 1000 : TIME_LIMIT);
        }

        function tick() {
            var left = TIME_LIMIT - elapsedMs() / 1000;
            if (left <= 0) { finish(false); return; }
            updateStats(tracker.snapshot());
        }

        function finish(completed) {
            if (finished) { return; }
            finished = true;
            clearInterval(tickId);
            input.disabled = true;
            keyboard.clearHighlight();
            var snap = tracker.snapshot(), ms = Math.min(elapsedMs(), TIME_LIMIT * 1000);
            timeEl.textContent = TypingCore.formatClock(TIME_LIMIT - ms / 1000);
            wpmEl.textContent = TypingCore.calcWpm(snap.correctInPlace, ms);
            accEl.textContent = snap.accuracy + '%';
            resultBox.style.display = 'block';
            resultBox.innerHTML = '<b>' + (completed ? 'Congratulations! You completed the text.' : "Time is up!") + '</b><br/>' +
                'WPM: ' + TypingCore.calcWpm(snap.correctInPlace, ms) + ' &nbsp; Accuracy: ' + snap.accuracy + '% &nbsp; ' +
                'Characters: ' + snap.correctInPlace + ' / ' + target.length;
        }

        function onInput() {
            if (finished) { return; }
            var v = input.value;
            if (v.length > target.length) { v = input.value = v.slice(0, target.length); }   // nothing to type past the end
            if (!startedAt && v.length > 0) {
                startedAt = Date.now();
                tickId = setInterval(tick, 250);
            }
            var snap = tracker.update(v);
            render(v);
            keyboard.highlight(snap.done ? '' : target.charAt(v.length));
            updateStats(snap);
            if (snap.done) { finish(true); }
        }

        function reset() {
            clearInterval(tickId);
            startedAt = 0; finished = false;
            tracker.reset();
            input.disabled = false; input.value = '';
            resultBox.style.display = 'none';
            keyboard.resetShift();
            render('');
            keyboard.highlight(target.charAt(0));
            wpmEl.textContent = '0'; accEl.textContent = '100%'; timeEl.textContent = TypingCore.formatClock(TIME_LIMIT);
            input.focus();
        }

        input.addEventListener('input', onInput);

        // Type Myanmar letters on an ordinary English keyboard.
        // Only when the OS keyboard is producing plain ASCII; if the user already has
        // a Myanmar keyboard switched on the browser gives us Myanmar characters and we leave it alone.
        input.addEventListener('keydown', function (e) {
            if (!layoutBox.checked || finished || e.isComposing || e.keyCode === 229) { return; }
            if (!e.key || e.key.length !== 1 || e.key.charCodeAt(0) > 127 || e.key === ' ') { return; }
            var ch = TypingCore.charFromKeyEvent(e, LAYOUT);
            if (ch === null) { return; }
            e.preventDefault();
            insertAtCaret(ch);
        });
        input.addEventListener('paste', function (e) { e.preventDefault(); });

        resetBtn.addEventListener('click', reset);
        newTextBtn.addEventListener('click', function () { window.location.reload(); });

        document.addEventListener('DOMContentLoaded', function () {
            if (!target) { display.textContent = 'No paragraph found. Ask your teacher to add one in the Admin page.'; input.disabled = true; return; }
            reset();
        });
    })();

    function goBack() {
        window.history.back();
    }
    </script>

</body>
</html>