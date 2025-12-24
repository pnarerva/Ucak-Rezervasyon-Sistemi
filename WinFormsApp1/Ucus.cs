using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Uçak_Rezervasyon_Sistemi
{
    public class Ucus : IDinamikFiyatlandirma
    {
        public int Id { get; set; }
        public string UcusNo { get; set; }
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public DateTime KalkisZamani { get; set; }
        public decimal TabanFiyat { get; set; }
        public bool AktifMi { get; set; } = true;
        public Ucak AtananUcak { get; set; }
        public decimal GuncelFiyat => DinamikFiyatHesapla();
        public int DoluKoltukSayisi { get; set; } = 0;

        public int Kapasite
        {
            get { return AtananUcak != null ? AtananUcak.ToplamKapasite : 0; }
        }

        public Ucus() { }

        public Ucus(string ucusNo, string kalkis, string varis, DateTime tarih, decimal tabanFiyat, Ucak ucak)
        {
            UcusNo = ucusNo;
            KalkisYeri = kalkis;
            VarisYeri = varis;
            KalkisZamani = tarih;
            TabanFiyat = tabanFiyat;
            AtananUcak = ucak;
            DoluKoltukSayisi = 0;
            AktifMi = true;
        }
        public decimal DinamikFiyatHesapla(bool isBusiness=false, decimal yuzdeIndirim = 0, decimal tutarIndirim = 0)
        {
            decimal fiyat = TabanFiyat;

            //Hafta sonu uçuşlarını %15 daha pahalı yapıyoruz.
            if (KalkisZamani.DayOfWeek == DayOfWeek.Saturday || KalkisZamani.DayOfWeek == DayOfWeek.Sunday)
            {
                fiyat *= 1.15m;
            }

            //Yaz Sezonu (Haziran-Ağustos) %20 zamlı fiyat yapıyoruz.
            if (KalkisZamani.Month >= 6 && KalkisZamani.Month <= 8)
            {
                fiyat *= 1.20m;
            }
            double dolulukOrani = 0;
            if (Kapasite > 0)
            {
                dolulukOrani = (double)DoluKoltukSayisi / Kapasite;
            }

            if (dolulukOrani > 0.90) fiyat *= 1.50m; //Son koltukları çok pahalı yapıyoruz.
            else if (dolulukOrani > 0.70) fiyat *= 1.30m;
            else if (dolulukOrani > 0.50) fiyat *= 1.10m;

            double kalanGun = (KalkisZamani - DateTime.Now).TotalDays;

            if (kalanGun > 90) fiyat *= 0.70m; //3 ay önce alan %30 daha ucuza alıyor.
            else if (kalanGun > 30) fiyat *= 0.90m; // 1 ay önce alan %10 ucuza alıyor.
            else if (kalanGun < 3) fiyat *= 1.50m; // Son 3 gün %50 zam yapıyoruz.
            else if (kalanGun < 7) fiyat *= 1.35m; // Son hafta %35 zam yapıyoruz.

            if (isBusiness)
            {
                fiyat *= 2.50m; //Business koltuklar normal fiyatın 2.5 katı oluyor.
            }

            if (yuzdeIndirim > 0)
            {
                //Eğer kupon oluşturulurken "10", "20" gibi tam sayı girildiyse bunu 100'e bölerek oran yapıyoruz, direkt oran olarak girildiyse dokunmuyoruz.
                decimal oran = yuzdeIndirim > 1 ? yuzdeIndirim / 100 : yuzdeIndirim;

                fiyat -= (fiyat * oran);
            }

            //Net para indirimi varsa onu da düşüyoruz.
            if (tutarIndirim > 0)
            {
                fiyat -= tutarIndirim;
            }

            if (fiyat < 0) fiyat = 0;

            return Math.Round(fiyat, 2);
        }

        public void KoltukAyir()
        {
            if (DoluKoltukSayisi >= Kapasite) throw new Exception("Uçak dolu!");
            DoluKoltukSayisi++;
        }

        public void KoltukBosaCikar()
        {
            if (DoluKoltukSayisi > 0) DoluKoltukSayisi--;
        }

        public static List<Ucus> Ara(string nereden, string nereye, DateTime tarih)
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
        public static List<Ucus> TumUcuslariGetir()
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Ucuslar
                         .Include(u => u.AtananUcak)
                         .OrderBy(u => u.KalkisZamani)
                         .ToList();
            }
        }
        public static bool UcakMusaitMi(int ucakId, DateTime istenenTarih, int haricTutulacakUcusId = 0)
        {
            using (var db = new UygulamaDbContext())
            {
                //Bir uçak seferden en az 4 saat sonra yeni sefere çıkabilir. Bu yüzden seçilen saatin 4 saat öncesi ve 4 saat sonrasına bakıyoruz.
                DateTime altSinir = istenenTarih.AddHours(-4);
                DateTime ustSinir = istenenTarih.AddHours(4);

                bool cakismaVar = db.Ucuslar
                    .Include(u => u.AtananUcak)
                    .Any(u => u.AtananUcak.Id == ucakId &&
                              u.AktifMi == true &&
                              u.Id != haricTutulacakUcusId &&
                              u.KalkisZamani > altSinir &&
                              u.KalkisZamani < ustSinir);

                return !cakismaVar;
            }
        }
    }
}