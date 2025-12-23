using Microsoft.EntityFrameworkCore; 
using System;
using System.Collections.Generic;
using System.Linq;

namespace Uçak_Rezervasyon_Sistemi
{
    public class Musteri : Kullanici 
    {
        private long _tcNo;
        private string _telNo;
        public string AdSoyad { get; set; }

        public long TcNo
        {
            get { return _tcNo; }
            set
            {
                string tcMetin = value.ToString();
                if (tcMetin.Length != 11)
                    throw new ArgumentException("HATA: TC Kimlik Numarası 11 haneli olmak zorundadır.");
                if (tcMetin.StartsWith("0"))
                    throw new ArgumentException("HATA: TC Kimlik Numarası 0 ile başlayamaz.");
                _tcNo = value;
            }
        }

        public string TelNo
        {
            get { return _telNo; }
            set
            {   //girilen numaradaki boşluk ya da "-" karakterinden kurtuluyoruz.
                string temizTel = value.Replace(" ", "").Replace("(", "").Replace(")", "").Replace("-", "");

                if (!long.TryParse(temizTel, out _))
                    throw new ArgumentException("HATA: Telefon numarası sadece rakamlardan oluşmalıdır.");
                if (temizTel.Length != 10)
                    throw new ArgumentException("HATA: Telefon numarası eksik veya hatalı girildi (10 hane olmalı).");

                _telNo = temizTel;
            }
        }

        public int Id { get; set; }
        public Musteri() { }

        public Musteri(string adSoyad, long tcNo, string telNo, string sifre)
        {
            this.AdSoyad = adSoyad;
            this.TcNo = tcNo;
            this.TelNo = telNo;
            this.Sifre = sifre;
            //Girilen Ad Soyad bilgisini alıp türkçe karakterleri ingilizce karakterlere dönüştürüyor ve boşlukları siliyoruz.
            string temizAd = adSoyad.ToLower().Trim().Replace(" ", "")
                             .Replace("ş", "s").Replace("ç", "c").Replace("ö", "o")
                             .Replace("ğ", "g").Replace("ü", "u").Replace("ı", "i");

            int siraNo = 1;
            try
            {
                using (var db = new UygulamaDbContext())
                {
                    siraNo = db.Musteriler.Count() + 1; //veritabanında kayıtlı olan müşteri sayısının bir fazlası artık bizim sıra numaramız oluyor.
                }
            }
            catch { }

            this.KullaniciAdi = temizAd + siraNo.ToString(); //Müşterimizin kullanıcı adı girdiği ad soyad bilgisi ve sistemde kayıtlı kaçıncı müşteri olduğu bilgisiyle oluşturuluyor.
        }

        public override Kullanici GirisYap(string kAdi, string girilenSifre)
        {
            using (var db = new UygulamaDbContext()) //Girilen bilgilerle eşleşen bir müşterinin veri tabanında olup olmadığına bakıyor.
            {
                return db.Musteriler.FirstOrDefault(m => m.KullaniciAdi == kAdi && m.Sifre == girilenSifre);
            }
        }

        public static List<Ucus> UcusAra(string nereden, string nereye, DateTime tarih)
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Ucuslar
                         .Include(u => u.AtananUcak)
                         .Where(u => u.KalkisYeri == nereden &&
                                     u.VarisYeri == nereye &&
                                     u.KalkisZamani.Date == tarih.Date)
                         .ToList();
            }
        }
        public void RezervasyonYap(Ucus secilenUcus, string koltukNo, bool isBusiness, decimal sonFiyat, int? kuponId = null)
        {
            using (var db = new UygulamaDbContext())
            {
                var dbUcus = db.Ucuslar.Include(u => u.AtananUcak).FirstOrDefault(u => u.Id == secilenUcus.Id);
                if (dbUcus == null) throw new Exception("Uçuş bulunamadı.");

                //Veritabanındaki kayıtlı rezervasyonlar içerisinde müşterinin bu uçuşa kayıtlı bir rezervasyonu olup olmadığını kontrol ediyor.
                bool zatenVarMi = db.Rezervasyonlar.Any(r =>
                    r.MusteriId == this.Id &&
                    r.UcusId == dbUcus.Id &&
                    r.AktifMi == true);

                if (zatenVarMi)
                    throw new Exception("Bu uçuş için zaten aktif bir biletiniz bulunmaktadır.");

                if (dbUcus.DoluKoltukSayisi >= dbUcus.AtananUcak.ToplamKapasite)
                    throw new Exception("Uçak tamamen dolu.");

                bool koltukDolu = db.Rezervasyonlar.Any(r => r.UcusId == dbUcus.Id && r.KoltukNo == koltukNo && r.AktifMi);
                if (koltukDolu) throw new Exception("Seçtiğiniz koltuk ne yazık ki dolu.");

                Rezervasyon yeniRez = new Rezervasyon
                {
                    MusteriId = this.Id,
                    UcusId = dbUcus.Id,
                    KoltukNo = koltukNo,
                    OdemeTutari = sonFiyat,
                    IslemTarihi = DateTime.Now,
                    AktifMi = true,
                    KuponId = kuponId
                };

                db.Rezervasyonlar.Add(yeniRez);
                dbUcus.DoluKoltukSayisi++;
                db.SaveChanges();
            }
        }

        public void RezervasyonIptalEt(int rezervasyonId)
        {
            using (var db = new UygulamaDbContext())
            {
                //Müşteriye ait silinmek istenen rezervasyonu buluyor.
                var rez = db.Rezervasyonlar.FirstOrDefault(r => r.Id == rezervasyonId && r.MusteriId == this.Id);

                if (rez != null && rez.AktifMi)
                {
                    rez.AktifMi = false; //rezervasyon aktifMi özelliğini false yapıyor.

                    //Uçağın yolcu sayısını azaltıyoruz.
                    var ucus = db.Ucuslar.Find(rez.UcusId);
                    if (ucus != null && ucus.DoluKoltukSayisi > 0)
                        ucus.DoluKoltukSayisi--;

                    db.SaveChanges();
                }
                else
                {
                    throw new Exception("İptal edilecek uygun rezervasyon bulunamadı.");
                }
            }
        }

        public List<Rezervasyon> GecmisUcuslariGetir()
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Rezervasyonlar
                         .Include(r => r.UcusBilgisi)
                         .Where(r => r.MusteriId == this.Id)
                         .OrderByDescending(r => r.IslemTarihi)
                         .ToList();
            }
        }
        public static void KayitOl(Musteri yeniMusteri)
        {
            using (var db = new UygulamaDbContext())
            {
                //Aynı kullanıcı adı var mı kontrol ediyoruz.
                bool kAdiVarMi = db.Musteriler.Any(m => m.KullaniciAdi == yeniMusteri.KullaniciAdi);
                if (kAdiVarMi)
                    throw new Exception("Bu kullanıcı adı zaten alınmış. Lütfen farklı bir tane deneyin.");

                //Aynı TC Kimlik No var mı kontrol ediyoruz.
                bool tcVarMi = db.Musteriler.Any(m => m.TcNo == yeniMusteri.TcNo);
                if (tcVarMi)
                    throw new Exception("Bu TC Kimlik numarası ile zaten bir kayıt mevcut.");

                db.Musteriler.Add(yeniMusteri);
                db.SaveChanges();
            }
        }
    }
}