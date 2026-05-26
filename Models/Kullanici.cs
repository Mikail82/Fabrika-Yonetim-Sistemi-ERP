using System.ComponentModel.DataAnnotations;

namespace AkilliFabrikaERP.Models
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [StringLength(50)]
        public string Departman { get; set; } = string.Empty;

        [StringLength(50)]
        public string Rol { get; set; } = string.Empty;

        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
    }
}