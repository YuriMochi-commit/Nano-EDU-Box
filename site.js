// Shared header behaviour: mobile menu + mobile dropdown (no arrow functions, works in old browsers)
(function () {
    function init() {
        var mm = document.getElementById('mobileMenu');
        var nav = document.getElementById('navMenu');
        if (mm && nav) {
            mm.addEventListener('click', function () { nav.classList.toggle('show'); });
        }
        var toggles = document.querySelectorAll('.dropdown-toggle');
        for (var i = 0; i < toggles.length; i++) {
            toggles[i].addEventListener('click', function (e) {
                if (window.innerWidth <= 768) {
                    e.preventDefault();
                    var sub = this.nextElementSibling;
                    if (sub) { sub.classList.toggle('show'); }
                }
            });
        }
        window.addEventListener('resize', function () {
            if (window.innerWidth > 768) {
                var menus = document.querySelectorAll('.dropdown-menu');
                for (var k = 0; k < menus.length; k++) { menus[k].classList.remove('show'); }
            }
        });
    }
    if (document.readyState === 'loading') { document.addEventListener('DOMContentLoaded', init); } else { init(); }
})();
