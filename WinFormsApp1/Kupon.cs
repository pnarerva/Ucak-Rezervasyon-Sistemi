using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uçak_Rezervasyon_Sistemi
{
    public class Kupon
    {
        public int Id { get; set; }
        public string Kod { get; set; }           
        public decimal YuzdeIndirim { get; set; }  
        public decimal TutarIndirim { get; set; }  
        public DateTime SonKullanmaTarihi { get; set; }
        public bool AktifMi { get; set; } = true;

        public static Kupon Bul(string kod) //Nesne oluşturmadan kullanabilmek için statik olarak tanımlıyoruz.
        {
            if (string.IsNullOrEmpty(kod)) return null;

            using (var db = new UygulamaDbContext())
            {
                return db.Kuponlar.FirstOrDefault(k =>
                    k.Kod == kod &&
                    k.AktifMi == true &&
                    k.SonKullanmaTarihi >= DateTime.Today);
            }
        }
        public static void Ekle(string kod, decimal yuzde, decimal tutar, DateTime tarih)
        {
            using (var db = new UygulamaDbContext())
            {
                if (db.Kuponlar.Any(k => k.Kod == kod))
                {
                    throw new Exception("Bu kupon kodu zaten var!");
                }

                var yeniKupon = new Kupon
                {
                    Kod = kod.ToUpper(),
                    YuzdeIndirim = yuzde,
                    TutarIndirim = tutar,
                    SonKullanmaTarihi = tarih,
                    AktifMi = true
                };

                db.Kuponlar.Add(yeniKupon);
                db.SaveChanges();
            }
        }
    }
}
