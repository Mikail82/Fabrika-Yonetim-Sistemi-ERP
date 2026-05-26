using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AkilliFabrikaERP.Models
{
    public class Siparis
    {
        [Key]
        public int Id { get; set; }

        public int MusteriId { get; set; }
        [ForeignKey("MusteriId")]
        public Musteri Musteri { get; set; }

        public DateTime SiparisTarihi { get; set; }
        public decimal ToplamTutar { get; set; }

        public ICollection<SiparisSatiri> SiparisSatirlari { get; set; }
    }
}