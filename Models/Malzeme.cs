using System.ComponentModel.DataAnnotations;

namespace AkilliFabrikaERP.Models
{
    public class Malzeme
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string MalzemeAdi { get; set; }

        public decimal MevcutMiktar { get; set; }
        public decimal KritikStokSeviyesi { get; set; }
    }
}