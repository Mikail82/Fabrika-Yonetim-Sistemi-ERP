using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AkilliFabrikaERP.Models
{
    public class UretimEmri
    {
        [Key]
        public int Id { get; set; }

        public int SiparisId { get; set; }
        [ForeignKey("SiparisId")]
        public Siparis Siparis { get; set; }

        public int UrunId { get; set; }
        [ForeignKey("UrunId")]
        public Urun Urun { get; set; }

        [StringLength(50)]
        public string Durum { get; set; } // Örn: Planlandı, Üretimde, Bitti
    }
}