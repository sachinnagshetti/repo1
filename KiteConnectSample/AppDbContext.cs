using KiteConnectSample.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiteConnectSample
{
    public class AppDbContext : DbContext
    {
        public DbSet<StocksHistoricalData> StocksHistoricalData { get; set; }

        public DbSet<KiteInstrument> KiteInstruments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=SACHIN;Database=kitedb1;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
