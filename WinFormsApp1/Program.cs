namespace Uçak_Rezervasyon_Sistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var _ = VeriYoneticisi.Instance; //Veritabanýný tetikliyoruz.
            ApplicationConfiguration.Initialize();
            Application.Run(new AnaSayfa());
        }
    }
}