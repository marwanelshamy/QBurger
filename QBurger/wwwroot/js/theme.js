(function () {
    var root = document.documentElement;
    var KEY = 'qb-theme';

    function setTheme(theme, persist) {
        root.setAttribute('data-theme', theme);
        if (persist) { try { localStorage.setItem(KEY, theme); } catch (e) { } }

        var label = theme === 'dark' ? 'التبديل للوضع الفاتح' : 'التبديل للوضع الغامق';
        document.querySelectorAll('[data-theme-toggle]').forEach(function (btn) {
            btn.setAttribute('aria-label', label);
            btn.setAttribute('title', label);
        });
        document.dispatchEvent(new CustomEvent('qb-theme-change', { detail: { theme: theme } }));
    }

    document.addEventListener('click', function (e) {
        if (!e.target.closest('[data-theme-toggle]')) return;

        root.classList.add('qb-theme-switching');          // smooth color transition
        setTheme(root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark', true);
        setTimeout(function () { root.classList.remove('qb-theme-switching'); }, 450);
    });

    setTheme(root.getAttribute('data-theme') === 'dark' ? 'dark' : 'light', false);
})();