using System.ComponentModel.DataAnnotations;

namespace DepoStok.Models
{
    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "E-posta alanı gereklidir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta / Kullanıcı Adı")]
        public string Email
        {
            get; set;
        }
        [Required(ErrorMessage = "Şifre alanı gereklidir.")]
        [StringLength(100, ErrorMessage = "{0} en az {2} ve en fazla {1} karakter uzunluğunda olmalıdır.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Şifre Tekrar")]
        [Compare("Password", ErrorMessage = "Şifre ile şifre tekrarı eşleşmiyor.")]
        public string ConfirmPassword { get; set; }
    }
}