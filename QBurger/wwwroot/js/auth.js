(function () {
    // إظهار / إخفاء كلمة السر
    document.querySelectorAll('[data-toggle-password]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var input = btn.closest('.qau-input-wrap').querySelector('input');
            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            btn.classList.toggle('qau-eye-on', show);
            btn.setAttribute('aria-label', show ? 'إخفاء كلمة السر' : 'إظهار كلمة السر');
        });
    });

    // قواعد كلمة السر + مقياس القوة (صفحة التسجيل بس)
    var pwd = document.querySelector('[data-password-main]');
    var rules = document.getElementById('qauRules');
    var strength = document.getElementById('qauStrength');
    if (!pwd || !rules || !strength) return;

    var tests = {
        len: function (v) { return v.length >= 6; },
        upper: function (v) { return /[A-Z]/.test(v); },
        lower: function (v) { return /[a-z]/.test(v); },
        digit: function (v) { return /\d/.test(v); },
        symbol: function (v) { return /[^A-Za-z0-9]/.test(v); }
    };

    function update() {
        var v = pwd.value;
        var passed = 0;
        rules.querySelectorAll('li').forEach(function (li) {
            var ok = tests[li.dataset.rule](v);
            li.classList.toggle('ok', ok);
            if (ok) passed++;
        });
        var level = v.length === 0 ? 0 : (passed <= 2 ? 1 : (passed === 3 ? 2 : (passed === 4 ? 3 : 4)));
        strength.dataset.level = level;
    }

    pwd.addEventListener('input', update);
    update();
})();