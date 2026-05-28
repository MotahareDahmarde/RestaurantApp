using System.ComponentModel.DataAnnotations;

namespace Resturant.Models
{
    public class Register
    {
        [Required(ErrorMessage = "وارد کردن ایمیل الزامی است")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل صحیح نیست")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Required(ErrorMessage = "وارد کردن کلمه عبور الزامی است")]
        [StringLength(100, ErrorMessage = "طول {0} باید حداقل {2} کاراکتر باشد.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور")]
        public string Password { get; set; }

        [Required(ErrorMessage = "تکرار کلمه عبور الزامی است")]
        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور")]
        [Compare("Password", ErrorMessage = "کلمه عبور و تکرار آن یکسان نیستند.")]
        public string ConfirmPassword { get; set; }
    }
}
