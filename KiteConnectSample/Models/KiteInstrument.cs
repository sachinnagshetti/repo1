using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiteConnectSample.Models
{
    public class KiteInstrument
    {
        [Key]
        public int Id { get; set; }

        public long InstrumentToken { get; set; }
        public int ExchangeToken { get; set; }
        public string TradingSymbol { get; set; }
        public string Name { get; set; }
        public decimal LastPrice { get; set; }
        public DateTime Expiry { get; set; }
        public decimal Strike { get; set; }
        public decimal TickSize { get; set; }
        public int LotSize { get; set; }
        public string InstrumentType { get; set; }
        public string Segment { get; set; }
        public string Exchange { get; set; }
    }
}
