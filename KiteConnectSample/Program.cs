using System;
using System.Threading.Tasks;
using KiteConnectSample.Helpers;
using KiteConnectSample.Helpers.Reader.ZerodhaReader;
using KiteConnectSample.Strategies;

namespace KiteConnectSample
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Select an option:");
            Console.WriteLine("1 - Fetch historical data");
            Console.WriteLine("2 - Analyse data (run strategy)");
            Console.WriteLine("  2a - Hello Strategy");
            Console.WriteLine("  2b - 4 Consecutive Green Weekly Candles");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var kiteService = new KiteService();

                    try
                    {
                        await kiteService.InitSessionAsync();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.ReadKey();
                        Environment.Exit(0);
                    }

                    kiteService.InitTicker();

                    foreach (string token in InstrumentTokens.All)
                    {
                        HistoricalStockDataGetter.GetHistoricalDataForAllStocks(kiteService.Kite, token, DateTime.Now);
                    }

                    kiteService.Ticker.Close();
                    break;

                case "2a":
                    new HelloStrategy().Execute();
                    break;

                case "2b":
                    new ConsecutiveGreenWeeksStrategy().Execute();
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            Console.WriteLine("\nProcessing completed. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
