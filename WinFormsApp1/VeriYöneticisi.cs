using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public class VeriYoneticisi
    {
        private static VeriYoneticisi _instance;
        public static VeriYoneticisi Instance => _instance ?? (_instance = new VeriYoneticisi());

        private VeriYoneticisi()
        {
            using (var db = new UygulamaDbContext())
            {
                //Veritabanını oluştur/güncelle
                db.Database.Migrate();

                bool degisiklikVar = false;

                //Varsayılan Admin
                if (!db.Adminler.Any())
                {
                    db.Adminler.Add(new Admin { KullaniciAdi = "admin", Sifre = "1234" });
                    degisiklikVar = true;
                }

                //Varsayılan Müşteri
                if (!db.Musteriler.Any())
                {
                    db.Musteriler.Add(new Musteri
                    {
                        AdSoyad = "Beyza Nur Ulukuş",
                        Sifre = "1234",
                        TelNo = "5551112233",
                        TcNo = 12345678900,
                        KullaniciAdi = "beyzanurulukus0"
                    });
                    degisiklikVar = true;
                }

                //Varsayılan Uçak ve Uçuş
                if (!db.Ucaklar.Any())
                {
                    var ucak = new Ucak
                    {
                        Model = "Boeing 737-800",
                        SeriNo = "TC-THY",
                        EkonomiKapasite = 150,
                        BusinessKapasite = 20,
                        AktifMi = true
                    };

                    db.Ucaklar.Add(ucak);
                    degisiklikVar = true;

                    if (!db.Ucuslar.Any())
                    {
                        var ucus = new Ucus
                        {
                            UcusNo = "TK1001",
                            KalkisYeri = "İstanbul",
                            VarisYeri = "Ankara",
                            KalkisZamani = new DateTime(2026, 06, 15, 19, 30, 0),
                            TabanFiyat = 2500,
                            AtananUcak = ucak, 
                            AktifMi = true
                        };
                        db.Ucuslar.Add(ucus);
                    }
                }

                if (degisiklikVar)
                {
                    db.SaveChanges();
                }
            }
        }
    }
}