using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uçak_Rezervasyon_Sistemi
{
    public interface IDinamikFiyatlandirma
    {
        decimal DinamikFiyatHesapla(bool isBusiness, decimal yuzdeIndirim, decimal tutarIndirim);
    }
}
