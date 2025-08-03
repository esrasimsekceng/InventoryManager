using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity; // <-- Bu 'using' satırının ekli olduğundan emin olun!

namespace DepoStok.Models
{
    public class MaterialLog
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public string ActionType { get; set; }
        public DateTime ActionDate { get; set; }
        public int Adet { get; set; }

        // --- BU ALANLARIN MEVCUT OLDUĞUNDAN EMİN OLUN ---
        public string UserId { get; set; }
        public virtual IdentityUser User { get; set; }
        // --- BİTTİ ---

        public virtual Material Material { get; set; }
    }
}