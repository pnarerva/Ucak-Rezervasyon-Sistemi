using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public class Rezervasyon
    {
        public int Id { get; set; }

        public string KoltukNo { get; set; }

        public decimal OdemeTutari { get; set; }

        public DateTime IslemTarihi { get; set; }

        public bool AktifMi { get; set; }
        public int MusteriId { get; set; }
        public Musteri Yolcu { get; set; }

        public int UcusId { get; set; }
        public Ucus UcusBilgisi { get; set; }
        public int? KuponId { get; set; }
        public Kupon KullanilanKupon { get; set; }
        public Rezervasyon() { }

        public Rezervasyon(Musteri yolcu, Ucus ucus, string koltukNo, decimal tutar)
        {
            this.Yolcu = yolcu;
            this.MusteriId = yolcu.Id;

            this.UcusBilgisi = ucus;
            this.UcusId = ucus.Id;

            this.KoltukNo = koltukNo;
            this.OdemeTutari = tutar;
            this.IslemTarihi = DateTime.Now;
            this.AktifMi = true;
        }

        public override string ToString()
        {
            string durum = AktifMi ? "Aktif" : "İptal Edildi";

            string ucusDetay = UcusBilgisi != null
                ? $"{UcusBilgisi.KalkisYeri} -> {UcusBilgisi.VarisYeri}"
                : "Uçuş Bilgisi Yüklenmedi";
            string tarih = UcusBilgisi != null
                ? UcusBilgisi.KalkisZamani.ToString("dd.MM.yyyy HH:mm")
                : "";
            return $"{ucusDetay} ({tarih}) | Koltuk: {KoltukNo} | {OdemeTutari:C2} | {durum}";
        }
    }
}