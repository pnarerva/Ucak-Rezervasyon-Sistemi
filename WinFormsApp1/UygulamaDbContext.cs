
using Microsoft.EntityFrameworkCore;
using System.IO;
using Uçak_Rezervasyon_Sistemi;


namespace Uçak_Rezervasyon_Sistemi
{
    public class UygulamaDbContext : DbContext
    {
       
        public DbSet<Admin> Adminler { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Ucus> Ucuslar { get; set; }
        public DbSet<Ucak> Ucaklar { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }
        public DbSet<Kupon> Kuponlar { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(Directory.GetCurrentDirectory(), "RezervasyonDB.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}