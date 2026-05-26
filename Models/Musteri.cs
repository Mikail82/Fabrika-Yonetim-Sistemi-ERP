using System.ComponentModel.DataAnnotations;

namespace AkilliFabrikaERP.Models
{
    public class Musteri
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string AdSoyad { get; set; }

        [StringLength(20)]
        public string Telefon { get; set; }

        public decimal KrediLimiti { get; set; }

        public ICollection<Siparis> Siparisler { get; set; }
    }
}