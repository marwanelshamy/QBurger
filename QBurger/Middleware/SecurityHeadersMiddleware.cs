using System.Security.Cryptography;

namespace QBurger.Middleware
{
    // Adds the baseline browser-enforced defences the app was missing: a nonce-based
    // Content-Security-Policy plus the standard hardening headers.
    //
    // The nonce is generated per request and published through HttpContext.Items so
    // Razor views can stamp it on their inline <script> blocks (see CspNonce()).
    // Any inline script without the nonce is refused by the browser, which is what
    // turns a stored-XSS or a compromised CDN into a no-op instead of a card skimmer.
    public class SecurityHeadersMiddleware
    {
        public const string NonceItemKey = "CspNonce";

        private readonly RequestDelegate _next;
        private readonly bool _isDevelopment;

        public SecurityHeadersMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _isDevelopment = env.IsDevelopment();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Hex rather than base64: Razor HTML-encodes '+' and '/' in an attribute
            // value, which still decodes correctly but makes the rendered nonce look
            // mismatched against the header when debugging.
            var nonce = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
            context.Items[NonceItemKey] = nonce;

            var headers = context.Response.Headers;

            headers["Content-Security-Policy"] = BuildPolicy(nonce);
            headers["X-Content-Type-Options"] = "nosniff";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["X-Frame-Options"] = "DENY";
            headers["Permissions-Policy"] = "camera=(), microphone=(), payment=(), usb=()";
            headers["Cross-Origin-Opener-Policy"] = "same-origin";

            await _next(context);
        }

        private string BuildPolicy(string nonce)
        {
            // style-src keeps 'unsafe-inline' because the views rely heavily on inline
            // style="" attributes. That is a far smaller risk than inline script and can
            // be tightened later by moving those into site.css.
            var directives = new List<string>
            {
                "default-src 'self'",
                $"script-src 'self' 'nonce-{nonce}' https://cdn.jsdelivr.net",
                "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com",
                "font-src 'self' https://fonts.gstatic.com data:",
                "img-src 'self' data: https://*.tile.openstreetmap.org",
                "connect-src 'self'",
                "frame-ancestors 'none'",
                "form-action 'self'",
                "base-uri 'self'",
                "object-src 'none'"
            };

            if (!_isDevelopment)
                directives.Add("upgrade-insecure-requests");

            return string.Join("; ", directives);
        }
    }

    public static class SecurityHeadersExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
            => app.UseMiddleware<SecurityHeadersMiddleware>();

        // Used from Razor as @Html.CspNonce() / nonce="@Context.CspNonce()".
        public static string CspNonce(this HttpContext context)
            => context.Items[SecurityHeadersMiddleware.NonceItemKey] as string ?? string.Empty;
    }
}
