using System;
using KiteConnect;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using KiteConnectSample.Models;
using KiteConnectSample.Helpers.Writer;
using Microsoft.EntityFrameworkCore;

namespace KiteConnectSample.Helpers.Reader.ZerodhaReader
{
    public class HistoricalStockDataGetter
    {
        private const int MaxRetries = 2;

        /// <summary>
        /// Fetches historical day-interval data for all given tokens.
        /// For each token, reads the last recorded date from DB and fetches from the next day until yesterday.
        /// </summary>
        public static void GetHistoricalDataForAllStocks(Kite kite, List<string> instrumentTokens)
        {
            DateTime yesterday = DateTime.Today.AddDays(-1);

            // Batch-load the last recorded date per instrument token from DB
            Dictionary<string, DateTime> lastDates;
            using (var db = new AppDbContext())
            {
                lastDates = db.StocksHistoricalData
                    .AsNoTracking()
                    .Where(s => s.isDayInterval && instrumentTokens.Contains(s.InstrumentationKey))
                    .GroupBy(s => s.InstrumentationKey)
                    .Select(g => new { Key = g.Key, MaxDate = g.Max(s => s.TimeStamp) })
                    .ToDictionary(x => x.Key, x => x.MaxDate);
            }

            foreach (string instrumentToken in instrumentTokens)
            {
                string stockName = InstrumentTokenReader.GetSymbolName(instrumentToken) ?? "";

                DateTime fromDate;
                if (lastDates.TryGetValue(instrumentToken, out DateTime lastDate))
                {
                    fromDate = lastDate.Date.AddDays(1);
                }
                else
                {
                    // No data exists yet — fetch last 5 years
                    fromDate = yesterday.AddYears(-5);
                }

                if (fromDate > yesterday)
                {
                    Console.WriteLine($"  {stockName} ({instrumentToken}): already up-to-date.");
                    continue;
                }

                Console.WriteLine($"  {stockName} ({instrumentToken}): fetching {fromDate:yyyy-MM-dd} to {yesterday:yyyy-MM-dd}...");

                List<Historical> historicalData = FetchWithRetry(kite, instrumentToken, fromDate, yesterday, stockName);

                if (historicalData == null || historicalData.Count == 0)
                {
                    Console.WriteLine($"  {stockName}: no data returned.");
                    continue;
                }

                var stocksHistoricalDatas = historicalData.Select(h => new StocksHistoricalData
                {
                    StockName = stockName,
                    InstrumentationKey = instrumentToken,
                    TimeStamp = h.TimeStamp,
                    Open = h.Open,
                    High = h.High,
                    Low = h.Low,
                    Close = h.Close,
                    Volume = h.Volume,
                    OI = h.OI,
                    isDayInterval = true
                }).ToList();

                HistoricalDataWriter.InsertHistoricalStockData(stocksHistoricalDatas);
                Console.WriteLine($"  {stockName}: inserted {stocksHistoricalDatas.Count} records.");
            }
        }

        /// <summary>
        /// Single-token overload for backward compatibility.
        /// </summary>
        public static void GetHistoricalDataForAllStocks(Kite kite, string instrumentToken, DateTime toDate)
        {
            GetHistoricalDataForAllStocks(kite, new List<string> { instrumentToken });
        }

        private static List<Historical> FetchWithRetry(Kite kite, string instrumentToken, DateTime fromDate, DateTime toDate, string stockName)
        {
            for (int attempt = 0; attempt <= MaxRetries; attempt++)
            {
                try
                {
                    var data = kite.GetHistoricalData(instrumentToken, fromDate, toDate, "day", false, false);
                    Thread.Sleep(500);
                    return data;
                }
                catch (InputException ex)
                {
                    Console.WriteLine($"  {stockName} ({instrumentToken}): skipped — {ex.Message}");
                    return null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  {stockName}: attempt {attempt + 1} failed — {ex.Message}");
                    if (attempt >= MaxRetries)
                    {
                        Console.WriteLine($"  {stockName}: skipping after {MaxRetries + 1} attempts.");
                        return null;
                    }
                    Thread.Sleep(1000 * (attempt + 1));
                }
            }
            return null;
        }
    }
}
