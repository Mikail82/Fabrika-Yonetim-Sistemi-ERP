using AkilliFabrikaERP.Data;
using AkilliFabrikaERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AkilliFabrikaERP.Pages.Malzemeler
{
    public class EkleModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EkleModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // [BindProperty] etiketi, HTML formundan gelen verilerin doğrudan bu nesneye dolmasını sağlar
        [BindProperty]
        public Malzeme YeniMalzeme { get; set; }

        public void OnGet()
        {
            // Sayfa ilk açıldığında çalışır. Ekleme sayfasında şu anlık burada bir işlem yapmamıza gerek yok.
        }

        // Formdaki "Kaydet" butonuna basıldığında (POST işlemi) burası çalışır
        public async Task<IActionResult> OnPostAsync()
        {
            // Eğer modelde bir hata varsa (örneğin zorunlu alan boşsa) aynı sayfayı hatalarla geri döndür
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Formdan gelen 'YeniMalzeme' verisini veritabanına ekle
            _context.Malzemeler.Add(YeniMalzeme);

            // Değişiklikleri SQL Server'a kaydet
            await _context.SaveChangesAsync();

            // Kayıt başarılıysa tekrar listeleme (Index) sayfasına yönlendir
            return RedirectToPage("./Index");
        }
    }
}