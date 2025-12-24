using Microsoft.EntityFrameworkCore; 
using System;
using System.Collections.Generic;
using System.Linq;

namespace Uçak_Rezervasyon_Sistemi
{
    public class Ucak
    {
        public int Id { get; set; }

        public string SeriNo { get; set; } 

        public string Model { get; set; }

        private int _ekonomiKapasite;
        private int _businessKapasite;

        public int EkonomiKapasite
        {
            get { return _ekonomiKapasite; }
            set
            {
                if (value < 0) throw new Exception("Kapasite 0'dan küçük olamaz.");
                _ekonomiKapasite = value;
            }
        }

        public int BusinessKapasite
        {
            get { return _businessKapasite; }
            set
            {
                if (value < 0) throw new Exception("Kapasite 0'dan küçük olamaz.");
                _businessKapasite = value;
            }
        }

        public int ToplamKapasite
        {
            get { return EkonomiKapasite + BusinessKapasite; }
            set { }
        }
        public bool AktifMi { get; set; }

        public Ucak() { }

        public Ucak(string seriNo, string model, int ecoKapasite, int busKapasite)
        {
            this.SeriNo = seriNo;
            this.Model = model;
            this.EkonomiKapasite = ecoKapasite;
            this.BusinessKapasite = busKapasite;
            this.AktifMi = true;
        }

        public override string ToString()
        {
            return $"{Model} ({SeriNo}) - Kapasite: {ToplamKapasite}";
        }
        public static List<Ucak> TumUcaklariGetir()
        {
            using (var db = new UygulamaDbContext())
            {
                //Sadece aktif uçakları getiriyoruz.
                return db.Ucaklar.Where(u => u.AktifMi).ToList();
            }
        }
        //Admin panelinde aynı uçaktan var mı diye bakmak için kullanıyoruz.
        public static Ucak GetirBySeriNo(string seriNo)
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Ucaklar.FirstOrDefault(u => u.SeriNo == seriNo);
            }
        }
        public static Ucak GetirById(int id)
        {
            using (var db = new UygulamaDbContext())
            {
                return db.Ucaklar.Find(id);
            }
        }
        public string UcakBilgi
        {
            get
            {
                return $"{Model} (Seri No: {SeriNo})";
            }
        }
    }
}