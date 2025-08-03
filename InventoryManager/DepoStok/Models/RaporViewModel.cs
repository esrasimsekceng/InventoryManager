using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace DepoStok.Models
{
    public class RaporViewModel
    {
        public List<MaterialLog> RaporSonuclari { get; set; }

        public SelectList Malzemeler { get; set; }
        public SelectList Personeller { get; set; } // YENİ EKLENDİ

        public int? SeciliMalzemeId { get; set; }
        public string SeciliPersonelId { get; set; } // YENİ EKLENDİ
        public string SeciliHareketTuru { get; set; } //değiştirdik
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }

        public RaporViewModel()
        {
            RaporSonuclari = new List<MaterialLog>();
        }
    }
}