using AkilliFabrikaERP.Data;
using AkilliFabrikaERP.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AkilliFabrikaERP.Pages.Urunler
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) { _context = context; }

        public IList<Urun> UrunListesi { get; set; }

        public async Task OnGetAsync()
        {
            UrunListesi = await _context.Urunler.ToListAsync();
        }
    }
}