using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiteConnectSample.Helpers.Reader
{
    public class InstrumentTokenReader
    {

        static AppDbContext context = new AppDbContext();

        public static string GetSymbolName(string instrumentToken)
        {
            //int total = context.KiteInstruments.Count();

            return context.KiteInstruments.First(i => i.InstrumentToken.Equals((long.Parse(instrumentToken)))).TradingSymbol ?? "";
        }
    }
}
