using System.ComponentModel.DataAnnotations;

namespace AkilliFabrikaERP.Models
{
    public class Urun
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string UrunKodu { get; set; }

        [Required, StringLength(100)]
        public string UrunAdi { get; set; }

        public decimal SatisFiyati { get; set; }

        public decimal UretimMaliyeti { get; set; }
        public ICollection<SiparisSatiri> SiparisSatirlari { get; set; }
        public ICollection<UretimEmri> UretimEmirleri { get; set; }
    }
}