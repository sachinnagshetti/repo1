using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using KiteConnectSample.Constants;
using KiteConnectSample.Helpers;
using KiteConnectSample.Helpers.Reader.ZerodhaReader;
using KiteConnectSample.Strategies;

namespace KiteConnectSample
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("Select an option:");
                Console.WriteLine("1 - Fetch historical data");
                Console.WriteLine("2 - Analyse data (run strategy)");
                Console.WriteLine("  2a - Hello Strategy");
                Console.WriteLine("  2b - 4 Consecutive Green Weekly Candles");
                Console.WriteLine("  2c - Analyse Green Weeks 10% Gain (6 months)");
                Console.WriteLine("  2d - Distribution Analysis (6M/1Y filter, 6M forward)");
                Console.WriteLine("  2e - Distribution Analysis (6M/1Y filter, 1Y forward)");
                Console.WriteLine("  2f - Find Support Levels for a Stock");
                Console.WriteLine("3 - Update Instrument List (from CSV)");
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

                        try
                        {
                            kiteService.InitTicker();
                            HistoricalStockDataGetter.GetHistoricalDataForAllStocks(kiteService.Kite, InstrumentTokens.All);
                        }
                        finally
                        {
                            kiteService.Ticker?.Close();
                        }
                        break;

                    case "2a":
                        new HelloStrategy().Execute();
                        break;

                    case "2b":
                        new ConsecutiveGreenWeeksStrategy().Execute();
                        break;

                    case "2c":
                        var cgwFile = FindLatestFile("ConsecutiveGreenWeeks", "ConsecutiveGreenWeeks");
                        if (cgwFile != null)
                            GreenWeeksGainAnalysis.Run(cgwFile);
                        break;

                    case "2d":
                        var gaFile = FindLatestFile("GreenWeeksGainAnalysis", "GreenWeeksGainAnalysis");
                        if (gaFile != null)
                            GreenWeeksGainAnalysis.RunDistributionAnalysis(gaFile);
                        break;

                    case "2e":
                        var ga1yFile = FindLatestFile("GreenWeeksGainAnalysis", "GreenWeeksGainAnalysis");
                        if (ga1yFile != null)
                            GreenWeeksGainAnalysis.RunDistributionAnalysis1Y(ga1yFile);
                        break;

                    case "2f":
                        new SupportFinder().Execute();
                        break;

                    case "3":
                        Console.Write("Enter CSV file path (or press Enter for default): ");
                        string csvPath = Console.ReadLine()?.Trim();
                        if (string.IsNullOrEmpty(csvPath))
                            csvPath = null;
                        ZerodhaInstrumentsReader.ReadAndInsertFromCsv(csvPath);
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("\nProcessing completed. Press any key to exit.");
            Console.ReadKey();
        }

        private static string FindLatestFile(string subfolder, string prefix)
        {
            string outputDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "output", subfolder);
            if (!Directory.Exists(outputDir))
            {
                Console.WriteLine($"Output folder not found: {outputDir}");
                return null;
            }

            var latest = Directory.GetFiles(outputDir, $"{prefix}_*.xlsx")
                .OrderByDescending(f => f)
                .FirstOrDefault();

            if (latest == null)
            {
                Console.WriteLine($"No {prefix}_*.xlsx files found in {outputDir}");
                return null;
            }

            Console.WriteLine($"Using: {Path.GetFileName(latest)}");
            return latest;
        }
    }
}
