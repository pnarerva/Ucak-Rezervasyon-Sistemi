using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uçak_Rezervasyon_Sistemi;

namespace Uçak_Rezervasyon_Sistemi
{
    public abstract class Kullanici
        {
            public int Id { get; set; }
            public string KullaniciAdi { get; set; }
            public string Sifre { get; set; }
            public abstract Kullanici GirisYap(string kAdi, string sifre);
        }
}
