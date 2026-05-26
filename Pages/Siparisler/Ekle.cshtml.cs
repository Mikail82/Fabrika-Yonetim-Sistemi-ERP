using System;
using System.Threading.Tasks;
using AkilliFabrikaERP.Data;
using AkilliFabrikaERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AkilliFabrikaERP.Pages.Siparisler
{
    public class EkleModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EkleModel(ApplicationDbContext context) { _context = context; }

        [BindProperty] public int SecilenMusteriId { get; set; }
        [BindProperty] public int SecilenUrunId { get; set; }
        [BindProperty] public int Miktar { get; set; }

        public SelectList MusteriListesi { get; set; } = null!;
        public SelectList UrunListesi { get; set; } = null!;

        public async Task OnGetAsync()
        {
            MusteriListesi = new SelectList(await _context.Musteriler.ToListAsync(), "Id", "AdSoyad");
            UrunListesi = new SelectList(await _context.Urunler.ToListAsync(), "Id", "UrunAdi");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var urun = await _context.Urunler.FindAsync(SecilenUrunId);
            if (urun == null) return Page();

            var yeniSiparis = new Siparis
            {
                MusteriId = SecilenMusteriId,
                SiparisTarihi = DateTime.Now,
                ToplamTutar = urun.SatisFiyati * Miktar
            };

            _context.Siparisler.Add(yeniSiparis);
            await _context.SaveChangesAsync();

            var detay = new SiparisSatiri
            {
                SiparisId = yeniSiparis.Id,
                UrunId = SecilenUrunId,
                Miktar = Miktar
            };

            _context.SiparisSatirlari.Add(detay);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}