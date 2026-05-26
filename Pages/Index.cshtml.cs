using AkilliFabrikaERP.Data;
using AkilliFabrikaERP.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AkilliFabrikaERP.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) { _context = context; }

        public int ToplamMusteri { get; set; }
        public int ToplamUrun { get; set; }
        public decimal ToplamCiro { get; set; }
        public decimal ToplamKar { get; set; }
        public int ToplamSatilanUrun { get; set; }

        public IList<Malzeme> KritikMalzemeler { get; set; } = new List<Malzeme>();
        public IList<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();

        public async Task OnGetAsync()
        {
            ToplamMusteri = await _context.Musteriler.CountAsync();
            ToplamUrun = await _context.Urunler.CountAsync();
            ToplamCiro = await _context.Siparisler.SumAsync(s => s.ToplamTutar);
            ToplamSatilanUrun = await _context.SiparisSatirlari.SumAsync(s => s.Miktar);

            // Gelişmiş LINQ INNER JOIN ile Kar Hesabı
            ToplamKar = await _context.SiparisSatirlari
                .Include(s => s.Urun)
                .SumAsync(s => (s.Urun.SatisFiyati - s.Urun.UretimMaliyeti) * s.Miktar);

            KritikMalzemeler = await _context.Malzemeler.Where(m => m.MevcutMiktar <= m.KritikStokSeviyesi).ToListAsync();
            Kullanicilar = await _context.Kullanicilar.ToListAsync();
        }
    }
}