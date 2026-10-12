using System.ComponentModel.DataAnnotations;

namespace QBurger.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "اكتب اسمك")]
        [StringLength(100, ErrorMessage = "الاسم طويل أوي")]
        [Display(Name = "الاسم بالكامل")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "اكتب الإيميل")]
        [EmailAddress(ErrorMessage = "الإيميل مش مكتوب صح")]
        [StringLength(256, ErrorMessage = "الإيميل طويل أوي")]
        [Display(Name = "الإيميل")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "اكتب رقم الموبايل")]
        [Phone(ErrorMessage = "رقم الموبايل مش صح")]
        [StringLength(20, ErrorMessage = "رقم الموبايل طويل أوي")]
        [Display(Name = "رقم الموبايل")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "اكتب كلمة السر")]
        [StringLength(128, MinimumLength = 10, ErrorMessage = "كلمة السر لازم تكون 10 حروف على الأقل")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة السر")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "أكّد كلمة السر")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "كلمتين السر مش متطابقين")]
        [Display(Name = "تأكيد كلمة السر")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "اكتب الإيميل")]
        [EmailAddress(ErrorMessage = "الإيميل مش مكتوب صح")]
        [StringLength(256)]
        [Display(Name = "الإيميل")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "اكتب كلمة السر")]
        [StringLength(128)]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة السر")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "فكّرني")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}