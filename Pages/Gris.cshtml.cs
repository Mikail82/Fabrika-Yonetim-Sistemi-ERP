using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AkilliFabrikaERP.Pages
{
    public class GrisModel : PageModel
    {
        public void OnGet() { }

        public IActionResult OnPost()
        {
            // Giriş butonuna basıldığı an doğrudan Dashboard sayfasına salla
            return RedirectToPage("/Index");
        }
    }
}