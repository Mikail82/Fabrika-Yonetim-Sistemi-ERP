using AkilliFabrikaERP.Data;
using AkilliFabrikaERP.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AkilliFabrikaERP.Pages.Malzemeler
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Veritabanı bağlantımızı (DbContext) bu sayfaya çağırıyoruz
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // HTML tarafına göndereceğimiz liste
        public IList<Malzeme> MalzemeListesi { get; set; }

        // Sayfa yüklendiğinde çalışacak metot (GET işlemi)
        public async Task OnGetAsync()
        {
            // Veritabanındaki Malzemeler tablosundaki tüm verileri listeye doldur
            MalzemeListesi = await _context.Malzemeler.ToListAsync();
        }
    }
}