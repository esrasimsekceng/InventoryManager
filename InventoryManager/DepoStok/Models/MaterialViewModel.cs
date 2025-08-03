using System.ComponentModel.DataAnnotations;

namespace DepoStok.Models // Proje adına göre düzeltildi
{
    public class MaterialViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Malzeme adı alanı boş bırakılamaz.")]
        [Display(Name = "Malzeme Adı")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Toplam adet alanı gereklidir.")]
        [Range(0, int.MaxValue, ErrorMessage = "Adet 0'dan küçük olamaz.")]
        [Display(Name = "Toplam Adet")]
        public int TotalQuantity { get; set; }

        [Required(ErrorMessage = "Bozuk adet alanı gereklidir.")]
        [Range(0, int.MaxValue, ErrorMessage = "Adet 0'dan küçük olamaz.")]
        [Display(Name = "Bozuk Adet")]
        public int FaultyQuantity { get; set; }
    }
}