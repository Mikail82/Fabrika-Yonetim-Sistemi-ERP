using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using AkilliFabrikaERP.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AkilliFabrikaERP.Pages
{
    public class DbYoneticiModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DbYoneticiModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string? SqlSorgusu { get; set; }

        public List<string> Kolonlar { get; set; } = new List<string>();
        public List<List<object>> Satirlar { get; set; } = new List<List<object>>();
        public string? HataMesaji { get; set; }
        public long GecenSureMs { get; set; }
        public Dictionary<string, int> TabloKayitSayilari { get; set; } = new Dictionary<string, int>();

        public async Task OnGetAsync()
        {
            // İlk açılışta hocaya gösterilecek güvenli temel sorgu
            SqlSorgusu = "SELECT * FROM Musteriler;";

            try
            {
                await TabloIstatistikleriniGetir();
            }
            catch (Exception ex)
            {
                HataMesaji = "Veritabanı bağlantı veya istatistik hatası: " + ex.Message;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                await TabloIstatistikleriniGetir();
            }
            catch { }

            if (string.IsNullOrWhiteSpace(SqlSorgusu))
            {
                HataMesaji = "Lütfen çalıştırmak için geçerli bir SQL sorgusu yazın.";
                return Page();
            }

            var watch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var connection = _context.Database.GetDbConnection();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = SqlSorgusu;
                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            Kolonlar.Add(reader.GetName(i));
                        }

                        while (await reader.ReadAsync())
                        {
                            var satir = new List<object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                satir.Add(reader.GetValue(i));
                            }
                            Satirlar.Add(satir);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HataMesaji = ex.Message;
            }
            finally
            {
                watch.Stop();
                GecenSureMs = watch.ElapsedMilliseconds;
                try { await _context.Database.CloseConnectionAsync(); } catch { }
            }

            return Page();
        }

        private async Task TabloIstatistikleriniGetir()
        {
            var tablolar = new[] { "Musteriler", "Urunler", "Siparisler", "SiparisSatirlari", "Malzemeler", "Kullanicilar" };
            var connection = _context.Database.GetDbConnection();
            await _context.Database.OpenConnectionAsync();

            foreach (var tablo in tablolar)
            {
                try
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = $"SELECT COUNT(*) FROM {tablo}";
                        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                        TabloKayitSayilari[tablo] = count;
                    }
                }
                catch
                {
                    // Tablo henüz oluşmadıysa veya ismi farklıysa sıfır bas geç, sayfayı kilitleme
                    TabloKayitSayilari[tablo] = 0;
                }
            }

            await _context.Database.CloseConnectionAsync();
        }
    }
}