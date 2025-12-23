using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Uçak_Rezervasyon_Sistemi
{
    public class Admin : Kullanici
    {
        public Admin() { }
        public override Kullanici GirisYap(string kAdi, string sifre)
        {
            using (var db = new UygulamaDbContext())
            {
                //Adminler tablosunda  girilen admin var mı diye arama yapıyoruz.
                return db.Adminler.FirstOrDefault(a => a.KullaniciAdi == kAdi && a.Sifre == sifre);
            }
        }
        public void YeniAdminEkle(string kAdi, string sifre)
        {
            using (var db = new UygulamaDbContext())
            {
                //Aynı isimde admin var mı diye kontrol ediyoruz.
                if (db.Adminler.Any(a => a.KullaniciAdi == kAdi))
                    throw new Exception("Bu kullanıcı adı zaten kullanılıyor.");

                var yeniAdmin = new Admin { KullaniciAdi = kAdi, Sifre = sifre };
                db.Adminler.Add(yeniAdmin);
                db.SaveChanges();
            }
        }
        public void UcakEkle(Ucak ucak)
        {
            using (var db = new UygulamaDbContext())
            {
                //Seri No kontrolü yapıyoruz.
                if (db.Ucaklar.Any(u => u.SeriNo == ucak.SeriNo))
                    throw new Exception("Bu seri numarasına sahip bir uçak zaten var.");

                db.Ucaklar.Add(ucak);
                db.SaveChanges();
            }
        }

        public void UcakGuncelle(Ucak guncellenecekUcak)
        {
            using (var db = new UygulamaDbContext())
            {
                db.Ucaklar.Update(guncellenecekUcak);
                db.SaveChanges();
            }
        }

        public void UcakSil(int ucakId)
        {
            using (var db = new UygulamaDbContext())
            {
                var ucak = db.Ucaklar.Find(ucakId);
                if (ucak != null)
                {
                    //Eğer bu uçağın planlanmış uçuşları varsa silinmemeli.
                    if (db.Ucuslar.Any(u => u.AtananUcak.Id == ucakId))
                        throw new Exception("Bu uçağa atanmış uçuşlar var, önce onları iptal ediniz.");

                    db.Ucaklar.Remove(ucak);
                    db.SaveChanges();
                }
            }
        }

        public List<Ucak> TumUcaklariGetir()
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Ucaklar.ToList();
            }
        }

        public void UcusEkle(Ucus ucus)
        {
            using (var db = new UygulamaDbContext())
            {
                if (ucus.AtananUcak == null)
                    throw new Exception("Uçuşa bir uçak atanmalıdır.");

                // Seçilen uçak veritabanında var mı diye id üzerinden veritabanından kontrol ediyoruz.
                if (ucus.AtananUcak.Id > 0)
                {
                    db.Attach(ucus.AtananUcak); //Bu uçak zaten varsa eklemiyoruz.
                }

                db.Ucuslar.Add(ucus);
                db.SaveChanges();
            }
        }

        public void UcusGuncelle(Ucus ucus)
        {
            using (var db = new UygulamaDbContext())
            {
                db.Ucuslar.Update(ucus);
                db.SaveChanges();
            }
        }

        public void UcusSil(int ucusId)
        {
            using (var db = new UygulamaDbContext())
            {
                var ucus = db.Ucuslar.Find(ucusId);
                if (ucus != null)
                {
                    // Uçuş silinirse rezervasyonları da siliyoruz.
                    var rezervasyonlar = db.Rezervasyonlar.Where(r => r.UcusId == ucusId).ToList();
                    db.Rezervasyonlar.RemoveRange(rezervasyonlar);

                    db.Ucuslar.Remove(ucus);
                    db.SaveChanges();
                }
            }
        }

        public List<Ucus> TumUcuslariGetir()
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Ucuslar.Include(u => u.AtananUcak).ToList();
            }
        }

        public List<Musteri> TumMusterileriGetir()
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Musteriler.ToList();
            }
        }

        public List<Rezervasyon> TumRezervasyonlariGetir()
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Rezervasyonlar
                         .Include(r => r.Yolcu)      // Müşteri bilgilerini çekiyoruz.
                         .Include(r => r.UcusBilgisi)  // Uçuş bilgilerini çekiyoruz.
                         .ThenInclude(u => u.AtananUcak) // Uçuşun içindeki Uçak bilgisini de çekiyoruz.
                         .OrderByDescending(r => r.IslemTarihi)
                         .ToList();
            }
        }
    }
}