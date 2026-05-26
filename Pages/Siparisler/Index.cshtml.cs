using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AkilliFabrikaERP.Data;
using AkilliFabrikaERP.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AkilliFabrikaERP.Pages.Siparisler
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) { _context = context; }

        public IList<Siparis> SiparisListesi { get; set; } = new List<Siparis>();

        public async Task OnGetAsync()
        {
            SiparisListesi = await _context.Siparisler
                .Include(s => s.Musteri)
                .OrderByDescending(s => s.SiparisTarihi)
                .ToListAsync();
        }
    }
}