using System;
using KiteConnect;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KiteConnectSample.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Runtime.InteropServices;
using KiteConnectSample.Helpers.Writer;
using System.Threading;

namespace KiteConnectSample.Helpers.Reader.ZerodhaReader
{
    public class HistoricalStockDataGetter
    {
        public static void GetHistoricalDataForAllStocks(Kite kite, string instrumentToken, DateTime toDate, string interval = "day", int noOfIterations = 1, int duration = 5) {

            const int maxRetries = 2;

            if (interval == "day") {

                string stockName = InstrumentTokenReader.GetSymbolName(instrumentToken) ?? "";

                while (noOfIterations > 0) {

                    DateTime fromDate = new DateTime(2025, 8, 15); //toDate.AddYears(-1 * duration);
                    int retryCount = 0;

                    List<Historical> historicalData = null;

                    while (true) {
                        try {
                            historicalData = GetHistoricalDataForStock(kite, instrumentToken, fromDate, toDate, interval, false, false);
                            
                            Thread.Sleep(1000);

                            break;
                        } catch (Exception ex) {
                            Console.WriteLine("exception" + stockName + "  " + noOfIterations+ ex.ToString());
                            if (retryCount >= maxRetries) {
                                Console.WriteLine("error -------------- " + stockName + " -------------- " + noOfIterations);
                                break;
                            }

                            retryCount++;
                            Thread.Sleep(1000 * retryCount);
                        }
                    }

                    if (historicalData == null) {
                        noOfIterations--;
                        toDate = fromDate.AddDays(-1);
                        continue;
                    }

                    List<StocksHistoricalData> stocksHistoricalDatas = new List<StocksHistoricalData>();

                    foreach(Historical historical in  historicalData) {

                        stocksHistoricalDatas.Add(new StocksHistoricalData()
                        {
                            StockName = stockName,
                            InstrumentationKey = instrumentToken,
                            TimeStamp = historical.TimeStamp,
                            Open = historical.Open,
                            High = historical.High,
                            Low = historical.Low,
                            Close = historical.Close,
                            Volume = historical.Volume,
                            OI = historical.OI,
                            isDayInterval = true
                        }); ;

                    }


                    //HistoricalDataWriter.InsertHistoricalStockData(stocksHistoricalDatas);
                    noOfIterations--;

                    toDate = fromDate.AddDays(-1);
                }

            }
        
        }

        public static List<Historical> GetHistoricalDataForStock(Kite kite, string instrumentToken, DateTime fromDate, DateTime toDate, string interval, bool continuous, bool oi)
        {
            return kite.GetHistoricalData(instrumentToken, fromDate, toDate, interval, continuous, oi);
        }

    }

}
