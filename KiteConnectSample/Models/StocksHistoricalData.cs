using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiteConnectSample.Models
{
    public class StocksHistoricalData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string StockName { get; set; }
        public string InstrumentationKey { get; set; }

        public DateTime TimeStamp { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public ulong Volume { get; set; }
        public ulong OI { get; set; }

        public DateTime createdDateTime { get; set; } = DateTime.UtcNow;

        public bool isDayInterval { get; set; }
    }
}
