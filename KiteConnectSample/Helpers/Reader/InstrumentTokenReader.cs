using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiteConnectSample.Helpers.Reader
{
    public class InstrumentTokenReader
    {

        public static string GetSymbolName(string instrumentToken)
        {
            if (!long.TryParse(instrumentToken, out var tokenValue))
                return "";

            using var context = new AppDbContext();
            return context.KiteInstruments.FirstOrDefault(i => i.InstrumentToken == tokenValue)?.TradingSymbol ?? "";
        }
    }
}
