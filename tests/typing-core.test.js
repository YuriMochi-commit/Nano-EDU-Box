// Run: node tests/typing-core.test.js
var assert = require('assert');
var T = require('../Scripts/typing-core.js');
var L = require('../Scripts/myanmar-layout.js');

// --- maths
assert.strictEqual(T.calcWpm(0, 60000), 0);
assert.strictEqual(T.calcWpm(50, 60000), 10);          // 50 chars/min = 10 wpm
assert.strictEqual(T.calcWpm(25, 30000), 10);
assert.strictEqual(T.calcWpm(5, 100), 5 * 1 > 0 ? T.calcWpm(5, 1000) : 0); // clamped to 1s
assert.strictEqual(T.calcAccuracy(0, 0), 100);
assert.strictEqual(T.calcAccuracy(9, 10), 90);
assert.strictEqual(T.calcAccuracy(11, 10), 100);
assert.strictEqual(T.formatClock(125), '02:05');
assert.strictEqual(T.formatClock(-3), '00:00');

// --- layout lookups
assert.deepStrictEqual(T.findKeyForChar('ဆ', L), { key: 'q', shift: false });
assert.deepStrictEqual(T.findKeyForChar('ဈ', L), { key: 'q', shift: true });
assert.deepStrictEqual(T.findKeyForChar('ရ', L), { key: '7', shift: true });
assert.deepStrictEqual(T.findKeyForChar('။', L), { key: '.', shift: true });
assert.deepStrictEqual(T.findKeyForChar(' ', L), { key: ' ', shift: false });
assert.strictEqual(T.findKeyForChar('Z', L), null);
assert.strictEqual(T.charFromKeyEvent({ code: 'KeyQ', shiftKey: false }, L), 'ဆ');
assert.strictEqual(T.charFromKeyEvent({ code: 'KeyQ', shiftKey: true }, L), 'ဈ');
assert.strictEqual(T.charFromKeyEvent({ code: 'KeyQ', ctrlKey: true }, L), null);
assert.strictEqual(T.charFromKeyEvent({ code: 'F5' }, L), null);
assert.strictEqual(T.charFromKeyEvent({ code: 'Space' }, L), ' ');
// every layout key can be found again
Object.keys(L).forEach(function (k) {
  [0, 1].forEach(function (lvl) {
    var hit = T.findKeyForChar(L[k][lvl], L);
    assert.ok(hit, 'missing ' + L[k][lvl]);
    assert.strictEqual(L[hit.key][hit.shift ? 1 : 0], L[k][lvl]);
  });
});
// every key in the keyboard rows exists in the layout
T.KEYBOARD_ROWS.forEach(function (r) { r.forEach(function (k) { assert.ok(L[k], k); }); });

// --- CharTracker: backspace must not count, a fixed typo costs one keystroke
var t = new T.CharTracker('abc');
t.update('a'); t.update('ax');               // typo
var s = t.update('a');                       // backspace
assert.strictEqual(s.totalKeys, 2); assert.strictEqual(s.correctKeys, 1);
s = t.update('ab'); s = t.update('abc');
assert.strictEqual(s.totalKeys, 4); assert.strictEqual(s.correctKeys, 3);
assert.strictEqual(s.accuracy, 75); assert.ok(s.done);
// a single early typo no longer poisons later keystrokes
t = new T.CharTracker('hello');
t.update('x'); t.update('xe'); s = t.update('xel');
assert.strictEqual(s.totalKeys, 3); assert.strictEqual(s.correctKeys, 2);   // 'e' and 'l' were right
assert.strictEqual(s.errorsNow, 1);

// --- WordSession
var w = new T.WordSession(['the', 'cat', 'sat']);
var r = w.input('t'); assert.strictEqual(r.event, 'typing'); assert.ok(r.prefixOk);
r = w.input('tx'); assert.ok(!r.prefixOk);
r = w.input('t');  assert.ok(r.prefixOk);                  // backspace
r = w.input('th'); r = w.input('the');
r = w.input('the '); assert.strictEqual(r.event, 'correct'); assert.ok(r.clear);
assert.strictEqual(w.index, 1); assert.strictEqual(w.score, 3);
assert.strictEqual(w.correctChars, 4);                      // "the" + space
// wrong word: penalised once, stays on same word
w.input('c'); w.input('ca'); w.input('cax');
r = w.input('cax '); assert.strictEqual(r.event, 'wrong'); assert.strictEqual(w.index, 1);
assert.strictEqual(w.score, 3 - 2);                         // ceil(3/2)=2
w.input('c'); w.input('ca'); w.input('cat');
r = w.input('cat '); assert.strictEqual(r.event, 'correct');
assert.strictEqual(w.score, 1 + 3);
// last word finishes without needing the space
w.input('s'); w.input('sa'); r = w.input('sat');
assert.strictEqual(r.event, 'done'); assert.ok(w.finished);
assert.strictEqual(w.correctChars, 4 + 4 + 3);
assert.ok(w.accuracy() <= 100 && w.accuracy() > 70);
// further input is ignored
assert.strictEqual(w.input('zzz').event, 'ignored');
// accuracy: perfect run = 100
var p = new T.WordSession(['a', 'b']);
p.input('a'); p.input('a '); p.input('b');
assert.strictEqual(p.accuracy(), 100);
// leading space is ignored, not a mistake
var q = new T.WordSession(['go']);
r = q.input(' '); assert.strictEqual(r.event, 'ignored'); assert.strictEqual(q.totalKeys, 0);

console.log('typing-core: all tests passed');
