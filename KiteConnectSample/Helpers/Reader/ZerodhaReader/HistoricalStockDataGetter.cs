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
        public static void GetHistoricalDataForStock(Kite kite, string instrumentToken, DateTime toDate, string interval = "day", int noOfIterations = 1, int duration = 5) {

            if (interval == "day") {

                string stockName = InstrumentTokenReader.GetSymbolName(instrumentToken) ?? "";

                while (noOfIterations > 0) {

                    DateTime fromDate = new DateTime(2025, 5, 25); //toDate.AddYears(-1 * duration);
                    int sleep = 1;

                    List<Historical> historicalData = null;

                    while (true) {
                        try {
                            historicalData = kite.GetHistoricalData( instrumentToken, fromDate, toDate, interval, false, false);
                            
                            Thread.Sleep(1000);

                            break;
                        } catch (Exception ex) {
                            Console.WriteLine("exception" + stockName + "  " + noOfIterations+ ex.ToString());
                            Thread.Sleep(1000 * sleep);
                            sleep++;
                            if (sleep == 15) {
                                Console.WriteLine("error -------------- " + stockName + " -------------- " + noOfIterations);
                                break;
                            }
                        }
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


    }

}
