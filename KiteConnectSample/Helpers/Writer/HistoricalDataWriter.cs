using KiteConnectSample.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiteConnectSample.Helpers.Writer
{
    public class HistoricalDataWriter
    {

        public static void InsertHistoricalStockData(List<StocksHistoricalData> historicalData) {

            using var context = new AppDbContext();
            context.StocksHistoricalData.AddRange(historicalData);
            context.SaveChanges();

        }
    }
}
