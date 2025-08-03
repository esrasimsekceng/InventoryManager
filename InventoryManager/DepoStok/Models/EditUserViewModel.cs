using System.ComponentModel.DataAnnotations;

namespace DepoStok.Models
{
    public class EditUserViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "E-posta alanı gereklidir.")]
        [EmailAddress]
        [Display(Name = "E-posta / Kullanıcı Adı")]
        public string Email { get; set; }
    }
}