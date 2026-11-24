/*
 * typing-core.js
 * Shared, framework-free logic for every typing page (English sentences,
 * Myanmar paragraphs, games).  Pure functions + small classes so the maths
 * (WPM, accuracy, keystroke counting) is identical everywhere and can be
 * unit-tested with Node:  node tests/typing-core.test.js
 *
 * Written in ES5 on purpose (old browsers / school computers).
 */
(function (root) {
    'use strict';

    /* ------------------------------------------------------------------ */
    /*  Physical key  <->  layout key                                      */
    /* ------------------------------------------------------------------ */

    var CODE_TO_KEY = {
        Backquote: '`', Minus: '-', Equal: '=',
        BracketLeft: '[', BracketRight: ']', Backslash: '\\',
        Semicolon: ';', Quote: '\'', Comma: ',', Period: '.', Slash: '/'
    };
    (function () {
        var i, letters = 'abcdefghijklmnopqrstuvwxyz';
        for (i = 0; i < letters.length; i++) { CODE_TO_KEY['Key' + letters.charAt(i).toUpperCase()] = letters.charAt(i); }
        for (i = 0; i <= 9; i++) { CODE_TO_KEY['Digit' + i] = String(i); }
    })();

    /** Rows used to draw the virtual keyboard. */
    var KEYBOARD_ROWS = [
        ['`', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '-', '='],
        ['q', 'w', 'e', 'r', 't', 'y', 'u', 'i', 'o', 'p', '[', ']', '\\'],
        ['a', 's', 'd', 'f', 'g', 'h', 'j', 'k', 'l', ';', '\''],
        ['z', 'x', 'c', 'v', 'b', 'n', 'm', ',', '.', '/']
    ];

    /** Which physical key (and Shift state) produces `ch` in `layout`? */
    function findKeyForChar(ch, layout) {
        if (ch === ' ') { return { key: ' ', shift: false }; }
        var k, pair;
        for (k in layout) {
            if (!Object.prototype.hasOwnProperty.call(layout, k)) { continue; }
            pair = layout[k];
            if (pair[0] === ch) { return { key: k, shift: false }; }
        }
        for (k in layout) {
            if (!Object.prototype.hasOwnProperty.call(layout, k)) { continue; }
            pair = layout[k];
            if (pair[1] === ch) { return { key: k, shift: true }; }
        }
        return null;
    }

    /**
     * Character a key press would produce in `layout`, or null when the event
     * is not a plain typing key (Ctrl/Alt/Meta shortcuts, F-keys, arrows...).
     * Uses event.code so it works no matter which OS keyboard language is on.
     */
    function charFromKeyEvent(e, layout) {
        if (e.ctrlKey || e.altKey || e.metaKey) { return null; }
        if (e.code === 'Space' || e.key === ' ') { return ' '; }
        var key = CODE_TO_KEY[e.code];
        if (!key || !layout[key]) { return null; }
        return layout[key][e.shiftKey ? 1 : 0];
    }

    /* ------------------------------------------------------------------ */
    /*  Maths                                                              */
    /* ------------------------------------------------------------------ */

    /** Standard typing-test WPM: one "word" = 5 characters. */
    function calcWpm(correctChars, elapsedMs) {
        if (!(correctChars > 0) || !(elapsedMs > 0)) { return 0; }
        var minutes = Math.max(elapsedMs, 1000) / 60000;   // ignore the first second's noise
        return Math.round((correctChars / 5) / minutes);
    }

    /** Percentage of keystrokes that were right. 100 before the first key. */
    function calcAccuracy(correctKeys, totalKeys) {
        if (!(totalKeys > 0)) { return 100; }
        var pct = Math.round((correctKeys / totalKeys) * 100);
        return Math.max(0, Math.min(100, pct));
    }

    function formatClock(totalSeconds) {
        var s = Math.max(0, Math.floor(totalSeconds));
        var m = Math.floor(s / 60), r = s % 60;
        return (m < 10 ? '0' : '') + m + ':' + (r < 10 ? '0' : '') + r;
    }

    /* ------------------------------------------------------------------ */
    /*  CharTracker  - used when the user types the whole text character    */
    /*  by character (Myanmar paragraph page).                              */
    /* ------------------------------------------------------------------ */

    function CharTracker(target) {
        this.target = target;
        this.reset();
    }
    CharTracker.prototype.reset = function () {
        this.value = '';
        this.total = 0;     // keystrokes that added a character
        this.correct = 0;   // ...of which matched the target at that position
    };
    /**
     * Call with the full <input> value after every `input` event.
     * Only characters that were ADDED count as keystrokes; Backspace is free
     * (the old code counted every key after one mistake as wrong).
     */
    CharTracker.prototype.update = function (newValue) {
        var prev = this.value, p = 0, max = Math.min(prev.length, newValue.length), i;
        while (p < max && prev.charAt(p) === newValue.charAt(p)) { p++; }
        for (i = p; i < newValue.length; i++) {
            this.total++;
            if (newValue.charAt(i) === this.target.charAt(i)) { this.correct++; }
        }
        this.value = newValue;
        return this.snapshot();
    };
    CharTracker.prototype.snapshot = function () {
        var typed = this.value, ok = 0, i;
        for (i = 0; i < typed.length; i++) {
            if (typed.charAt(i) === this.target.charAt(i)) { ok++; }
        }
        return {
            typed: typed,
            correctInPlace: ok,                 // characters currently right
            errorsNow: typed.length - ok,       // characters currently wrong
            totalKeys: this.total,
            correctKeys: this.correct,
            accuracy: calcAccuracy(this.correct, this.total),
            done: typed === this.target
        };
    };

    /* ------------------------------------------------------------------ */
    /*  WordSession - word-by-word typing (English sentence page).          */
    /* ------------------------------------------------------------------ */

    function WordSession(words) {
        this.words = words;
        this.reset();
    }
    WordSession.prototype.reset = function () {
        this.index = 0;
        this.score = 0;
        this.correctChars = 0;  // characters of correctly typed words (+ the spaces between them)
        this.totalKeys = 0;
        this.correctKeys = 0;
        this.penalized = [];
        this.prevValue = '';
        this.finished = false;
    };
    WordSession.prototype.current = function () { return this.words[this.index]; };

    /**
     * Feed the full input value after each `input` event.
     * Returns { event, clear, prefixOk } where event is one of
     *   'typing'  - still inside the word
     *   'correct' - word submitted correctly, moved on
     *   'wrong'   - word submitted wrongly (stays on same word)
     *   'done'    - last word finished
     *   'ignored' - nothing to do
     */
    WordSession.prototype.input = function (value) {
        if (this.finished) { return { event: 'ignored', clear: true, prefixOk: true }; }

        var target = this.words[this.index];
        var submitted = /\s$/.test(value);
        var word = value.replace(/^\s+|\s+$/g, '');
        var prev = this.prevValue, p = 0, max = Math.min(prev.length, value.length), i, ch;

        while (p < max && prev.charAt(p) === value.charAt(p)) { p++; }

        // keystroke accounting (only added characters count)
        for (i = p; i < value.length; i++) {
            ch = value.charAt(i);
            if (/\s/.test(ch)) {
                if (word.length === 0) { continue; }           // stray space before typing: ignore
                this.totalKeys++;
                if (word === target) { this.correctKeys++; }
            } else {
                this.totalKeys++;
                if (ch === target.charAt(i)) { this.correctKeys++; }
            }
        }

        if (submitted) {
            this.prevValue = '';
            if (word.length === 0) { return { event: 'ignored', clear: true, prefixOk: true }; }
            if (word === target) { return this._accept(target); }
            if (!this.penalized[this.index]) {
                this.score = Math.max(0, this.score - Math.ceil(target.length / 2));
                this.penalized[this.index] = true;
            }
            return { event: 'wrong', clear: true, prefixOk: false };
        }

        this.prevValue = value;

        // last word: finish as soon as it is typed exactly (no trailing space needed)
        if (this.index === this.words.length - 1 && word === target) {
            this.prevValue = '';
            return this._accept(target);
        }
        return { event: 'typing', clear: false, prefixOk: target.indexOf(word) === 0 };
    };
    WordSession.prototype._accept = function (target) {
        var last = this.index === this.words.length - 1;
        this.score += target.length;
        this.correctChars += target.length + (last ? 0 : 1);
        this.penalized[this.index] = false;
        this.index++;
        if (this.index >= this.words.length) { this.finished = true; }
        return { event: this.finished ? 'done' : 'correct', clear: true, prefixOk: true };
    };
    WordSession.prototype.accuracy = function () { return calcAccuracy(this.correctKeys, this.totalKeys); };

    /* ------------------------------------------------------------------ */
    /*  Virtual keyboard (DOM) - browser only                               */
    /* ------------------------------------------------------------------ */

    /**
     * Draws a clickable keyboard into `container`.
     * options.onChar(ch)      - a character key / space was clicked
     * options.onBackspace()   - the backspace key was clicked
     * Returns { highlight(ch), clearHighlight(), resetShift() }
     */
    function renderKeyboard(container, layout, options) {
        options = options || {};
        var doc = container.ownerDocument;
        var shiftOn = false, shiftEls = [], keyEls = {}, spaceEl = null;

        container.innerHTML = '';

        function mk(cls, text, dataKey) {
            var d = doc.createElement('div');
            d.className = cls;
            if (text !== undefined && text !== null) { d.textContent = text; }
            if (dataKey !== undefined) { d.setAttribute('data-key', dataKey); }
            return d;
        }
        function paintShift() {
            var i;
            for (i = 0; i < shiftEls.length; i++) {
                if (shiftOn) { shiftEls[i].classList.add('key-highlight'); } else { shiftEls[i].classList.remove('key-highlight'); }
            }
            for (var k in keyEls) {
                if (Object.prototype.hasOwnProperty.call(keyEls, k)) {
                    keyEls[k].firstChild.textContent = layout[k][shiftOn ? 1 : 0];
                }
            }
        }
        function makeShift() {
            var s = mk('key key-wide', 'Shift', 'Shift');
            s.addEventListener('click', function () { shiftOn = !shiftOn; paintShift(); });
            shiftEls.push(s);
            return s;
        }

        KEYBOARD_ROWS.forEach(function (row, rowIndex) {
            var rowEl = mk('keyboard-row');
            if (rowIndex === 3) { rowEl.appendChild(makeShift()); }
            row.forEach(function (k) {
                var el = mk('key', null, k);
                el.appendChild(doc.createTextNode(layout[k][0]));
                el.addEventListener('click', function () {
                    var ch = layout[k][shiftOn ? 1 : 0];
                    if (shiftOn) { shiftOn = false; paintShift(); }
                    if (options.onChar) { options.onChar(ch); }
                });
                keyEls[k] = el;
                rowEl.appendChild(el);
            });
            if (rowIndex === 0) {
                var bs = mk('key key-wide', '←', 'Backspace');
                bs.addEventListener('click', function () { if (options.onBackspace) { options.onBackspace(); } });
                rowEl.appendChild(bs);
            }
            if (rowIndex === 3) { rowEl.appendChild(makeShift()); }
            container.appendChild(rowEl);
        });

        var spaceRow = mk('keyboard-row');
        spaceEl = mk('key key-space', 'Space', ' ');
        spaceEl.addEventListener('click', function () { if (options.onChar) { options.onChar(' '); } });
        spaceRow.appendChild(spaceEl);
        container.appendChild(spaceRow);

        function clearHighlight() {
            var k, i;
            for (k in keyEls) { if (Object.prototype.hasOwnProperty.call(keyEls, k)) { keyEls[k].classList.remove('key-highlight'); } }
            spaceEl.classList.remove('key-highlight');
            for (i = 0; i < shiftEls.length; i++) { shiftEls[i].classList.remove('key-highlight'); }
            if (shiftOn) { for (i = 0; i < shiftEls.length; i++) { shiftEls[i].classList.add('key-highlight'); } }
        }

        return {
            clearHighlight: clearHighlight,
            resetShift: function () { shiftOn = false; paintShift(); },
            /** Highlight the key (and Shift) needed to type `ch`. */
            highlight: function (ch) {
                var hit, i;
                clearHighlight();
                if (ch === undefined || ch === null || ch === '') { return; }
                hit = findKeyForChar(ch, layout);
                if (!hit) { return; }
                if (hit.key === ' ') { spaceEl.classList.add('key-highlight'); return; }
                keyEls[hit.key].classList.add('key-highlight');
                if (hit.shift) { for (i = 0; i < shiftEls.length; i++) { shiftEls[i].classList.add('key-highlight'); } }
            }
        };
    }

    var api = {
        CODE_TO_KEY: CODE_TO_KEY,
        KEYBOARD_ROWS: KEYBOARD_ROWS,
        findKeyForChar: findKeyForChar,
        charFromKeyEvent: charFromKeyEvent,
        calcWpm: calcWpm,
        calcAccuracy: calcAccuracy,
        formatClock: formatClock,
        CharTracker: CharTracker,
        WordSession: WordSession,
        renderKeyboard: renderKeyboard
    };

    if (typeof module !== 'undefined' && module.exports) { module.exports = api; }
    else { root.TypingCore = api; }
})(typeof window !== 'undefined' ? window : this);
