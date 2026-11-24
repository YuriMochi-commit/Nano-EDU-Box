/*
 * Myanmar (Pyidaungsu / "mm basic") keyboard layout.
 * Source: X.Org XKB symbols file "mm" (level 1 = normal, level 2 = Shift).
 * Key = the physical (US QWERTY) key, value = [normal character, shifted character].
 */
(function (root) {
    'use strict';
    var MYANMAR_LAYOUT = {
        '`': ['`', 'ဎ'],
        '1': ['၁', 'ဍ'],
        '2': ['၂', 'ၒ'],
        '3': ['၃', 'ဋ'],
        '4': ['၄', '$'],
        '5': ['၅', '%'],
        '6': ['၆', '^'],
        '7': ['၇', 'ရ'],
        '8': ['၈', '*'],
        '9': ['၉', '('],
        '0': ['၀', ')'],
        '-': ['-', '_'],
        '=': ['=', '+'],
        'q': ['ဆ', 'ဈ'],
        'w': ['တ', 'ဝ'],
        'e': ['န', 'ဣ'],
        'r': ['မ', '၎'],
        't': ['အ', 'ဤ'],
        'y': ['ပ', '၌'],
        'u': ['က', 'ဥ'],
        'i': ['င', '၍'],
        'o': ['သ', 'ဿ'],
        'p': ['စ', 'ဏ'],
        '[': ['ဟ', 'ဧ'],
        ']': ['ဩ', 'ဪ'],
        '\\': ['၏', '\\'],
        'a': ['ေ', 'ဗ'],
        's': ['ျ', 'ှ'],
        'd': ['ိ', 'ီ'],
        'f': ['်', '္'],
        'g': ['ါ', 'ွ'],
        'h': ['့', 'ံ'],
        'j': ['ြ', 'ဲ'],
        'k': ['ု', 'ဒ'],
        'l': ['ူ', 'ဓ'],
        ';': ['း', 'ဂ'],
        '\'': ['\'', '"'],
        'z': ['ဖ', 'ဇ'],
        'x': ['ထ', 'ဌ'],
        'c': ['ခ', 'ဃ'],
        'v': ['လ', 'ဠ'],
        'b': ['ဘ', 'ယ'],
        'n': ['ည', 'ဉ'],
        'm': ['ာ', 'ဦ'],
        ',': [',', '၊'],
        '.': ['.', '။'],
        '/': ['/', '?']
    };
    if (typeof module !== 'undefined' && module.exports) { module.exports = MYANMAR_LAYOUT; }
    else { root.MYANMAR_LAYOUT = MYANMAR_LAYOUT; }
})(typeof window !== 'undefined' ? window : this);
