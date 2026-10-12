// Replaces the inline onsubmit="return confirm(...)" handlers that the admin
// delete forms used to carry. Inline event handlers are blocked by the
// nonce-based Content-Security-Policy (a nonce can't be attached to an
// attribute), so the prompt is wired up here instead.
//
// Usage: <form ... data-confirm="Delete this for good?">
(function () {
    document.addEventListener('submit', function (event) {
        var form = event.target;
        if (!(form instanceof HTMLFormElement)) return;

        var message = form.dataset.confirm;
        if (!message) return;

        if (!window.confirm(message)) {
            event.preventDefault();
        }
    });
})();
