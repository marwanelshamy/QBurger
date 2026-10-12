using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QBurger.Core.Models;
using QBurger.ViewModels.Account;

namespace QBurger.Controllers
{
    // Per-IP throttle on top of Identity's per-account lockout: lockout stops guessing
    // one account's password, this stops spraying many accounts and registration spam.
    [EnableRateLimiting("auth")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new RegisterViewModel());
        }

        // POST /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var email = vm.Email.Trim();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                PhoneNumber = vm.PhoneNumber.Trim(),
                FullName = vm.FullName.Trim()
            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var message in result.Errors.Select(TranslateIdentityError).Distinct())
                ModelState.AddModelError(string.Empty, message);

            return View(vm);
        }

        // GET /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            // lockoutOnFailure: true is what actually arms the lockout policy configured
            // in AddInfrastructure — without it, logins can be guessed indefinitely.
            var result = await _signInManager.PasswordSignInAsync(
                vm.Email.Trim(), vm.Password, vm.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                    return Redirect(vm.ReturnUrl);

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty,
                    "الحساب مقفول مؤقتًا بسبب محاولات دخول كثيرة — جرّب تاني بعد ١٥ دقيقة.");
                return View(vm);
            }

            // Same message for "no such user" and "wrong password" so the form can't
            // be used to find out which emails are registered.
            ModelState.AddModelError(string.Empty, "الإيميل أو كلمة السر مش صح.");
            return View(vm);
        }

        // POST /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private static string TranslateIdentityError(IdentityError error) => error.Code switch
        {
            "DuplicateEmail" or "DuplicateUserName" => "الإيميل ده مسجّل قبل كده — جرّب تسجّل دخول.",
            "PasswordTooShort" => "كلمة السر لازم تكون 10 حروف على الأقل.",
            "PasswordRequiresUniqueChars" => "كلمة السر لازم فيها 4 حروف مختلفة على الأقل.",
            "PasswordRequiresDigit" => "كلمة السر لازم فيها رقم واحد على الأقل.",
            "PasswordRequiresLower" => "كلمة السر لازم فيها حرف صغير (a-z).",
            "PasswordRequiresUpper" => "كلمة السر لازم فيها حرف كبير (A-Z).",
            "PasswordRequiresNonAlphanumeric" => "كلمة السر لازم فيها رمز خاص زي @ أو !",
            "InvalidEmail" => "الإيميل مش مكتوب صح.",
            _ => "حصل خطأ وإحنا بننشئ الحساب — جرّب تاني."
        };
    }
}