using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DepoStok.Models // Proje adının "DepoStok" olduğundan emin ol
{
    public class Material
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Malzeme adı boş bırakılamaz.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Toplam adet boş bırakılamaz.")]
        [Range(0, int.MaxValue)]
        public int TotalQuantity { get; set; }

        [Required(ErrorMessage = "Bozuk adet boş bırakılamaz.")]
        [Range(0, int.MaxValue)]
        public int FaultyQuantity { get; set; }

        // Bu, Material ve MaterialLog arasındaki ilişkiyi kurar.
        public virtual ICollection<MaterialLog> MaterialLogs { get; set; }
    }
}