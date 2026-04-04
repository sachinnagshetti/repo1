using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using KiteConnectSample.Models;

namespace KiteConnectSample.Strategies
{
    public class ConsecutiveGreenWeeksStrategy : IStrategy
    {
        public string Name => "4 Consecutive Green Weekly Candles";

        private const int RequiredConsecutiveGreenWeeks = 4;

        public void Execute()
        {
            DateTime twoYearsAgo = DateTime.Now.AddYears(-2);

            List<StocksHistoricalData> allData;

            using (var db = new AppDbContext())
            {
                allData = db.StocksHistoricalData
                    .AsNoTracking()
                    .Where(s => s.isDayInterval && s.TimeStamp >= twoYearsAgo)
                    .Select(s => new StocksHistoricalData
                    {
                        InstrumentationKey = s.InstrumentationKey,
                        StockName = s.StockName,
                        TimeStamp = s.TimeStamp,
                        Open = s.Open,
                        Close = s.Close,
                        High = s.High,
                        Low = s.Low
                    })
                    .OrderBy(s => s.InstrumentationKey)
                    .ThenBy(s => s.TimeStamp)
                    .ToList();
            }

            var groupedByInstrument = allData.GroupBy(s => s.InstrumentationKey);

            var results = new List<GreenWeekResult>();

            foreach (var group in groupedByInstrument)
            {
                string instrumentKey = group.Key;
                string stockName = group.First().StockName;

                var weeklyCandles = BuildWeeklyCandles(group.ToList());

                var consecutiveRanges = FindConsecutiveGreenWeeks(weeklyCandles, RequiredConsecutiveGreenWeeks);

                foreach (var range in consecutiveRanges)
                {
                    results.Add(new GreenWeekResult
                    {
                        InstrumentationKey = instrumentKey,
                        StockName = stockName,
                        StartWeek = range.Item1,
                        EndWeek = range.Item2
                    });
                }
            }

            Console.WriteLine($"\nFound {results.Count} occurrence(s) of {RequiredConsecutiveGreenWeeks} consecutive green weekly candles:\n");

            foreach (var result in results)
            {
                Console.WriteLine($"  {result.StockName} ({result.InstrumentationKey}): {result.StartWeek:yyyy-MM-dd} to {result.EndWeek:yyyy-MM-dd}");
            }

            if (results.Count == 0)
            {
                Console.WriteLine("  No instruments matched the criteria.");
            }

            ExportToExcel(results);
        }

        private static void ExportToExcel(List<GreenWeekResult> results)
        {
            ExcelPackage.License.SetNonCommercialOrganization("KiteConnectSample");

            string outputDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "output", "ConsecutiveGreenWeeks");
            Directory.CreateDirectory(outputDir);
            string fileName = Path.Combine(outputDir, $"ConsecutiveGreenWeeks_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            var file = new FileInfo(fileName);

            using (var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets.Add("Results");

                worksheet.Cells[1, 1].Value = "Stock Name";
                worksheet.Cells[1, 2].Value = "Instrumentation Key";
                worksheet.Cells[1, 3].Value = "Start Week";
                worksheet.Cells[1, 4].Value = "End Week";

                using (var headerRange = worksheet.Cells[1, 1, 1, 4])
                {
                    headerRange.Style.Font.Bold = true;
                }

                for (int i = 0; i < results.Count; i++)
                {
                    int row = i + 2;
                    worksheet.Cells[row, 1].Value = results[i].StockName;
                    worksheet.Cells[row, 2].Value = results[i].InstrumentationKey;
                    worksheet.Cells[row, 3].Value = results[i].StartWeek.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 4].Value = results[i].EndWeek.ToString("yyyy-MM-dd");
                }

                worksheet.Cells.AutoFitColumns();
                package.Save();
            }

            Console.WriteLine($"\nResults exported to: {file.FullName}");
        }

        private static List<WeeklyCandle> BuildWeeklyCandles(List<StocksHistoricalData> dailyData)
        {
            var weeklyCandles = new List<WeeklyCandle>();

            // Group daily candles by ISO week (Mon-Sun).
            // This handles holidays and irregular trading days naturally:
            // - If Monday is a holiday, the first trading day of the week becomes the open.
            // - If Friday is a holiday, the last trading day of the week becomes the close.
            // - Saturday/Sunday trading days fall into the correct ISO week.
            var byWeek = dailyData
                .GroupBy(d => GetIsoWeekKey(d.TimeStamp))
                .OrderBy(g => g.Key);

            foreach (var weekGroup in byWeek)
            {
                var days = weekGroup.OrderBy(d => d.TimeStamp).ToList();

                weeklyCandles.Add(new WeeklyCandle
                {
                    WeekStart = days.First().TimeStamp,
                    WeekEnd = days.Last().TimeStamp,
                    Open = days.First().Open,
                    Close = days.Last().Close,
                    High = days.Max(d => d.High),
                    Low = days.Min(d => d.Low)
                });
            }

            return weeklyCandles;
        }

        private static List<Tuple<DateTime, DateTime>> FindConsecutiveGreenWeeks(List<WeeklyCandle> candles, int required)
        {
            var ranges = new List<Tuple<DateTime, DateTime>>();
            int consecutiveCount = 0;
            int streakStartIndex = 0;
            bool alreadyRecorded = false;

            for (int i = 0; i < candles.Count; i++)
            {
                if (candles[i].IsGreen)
                {
                    if (consecutiveCount == 0)
                    {
                        streakStartIndex = i;
                        alreadyRecorded = false;
                    }

                    consecutiveCount++;

                    if (consecutiveCount == required && !alreadyRecorded)
                    {
                        ranges.Add(Tuple.Create(
                            candles[streakStartIndex].WeekStart,
                            candles[i].WeekEnd));
                        alreadyRecorded = true;
                    }
                }
                else
                {
                    consecutiveCount = 0;
                }
            }

            return ranges;
        }

        /// <summary>
        /// Returns a string key "YYYY-WW" based on ISO 8601 week numbering (weeks start on Monday).
        /// </summary>
        private static string GetIsoWeekKey(DateTime date)
        {
            int week = ISOWeek.GetWeekOfYear(date);
            int year = ISOWeek.GetYear(date);
            return $"{year}-{week:D2}";
        }

        private class WeeklyCandle
        {
            public DateTime WeekStart { get; set; }
            public DateTime WeekEnd { get; set; }
            public decimal Open { get; set; }
            public decimal Close { get; set; }
            public decimal High { get; set; }
            public decimal Low { get; set; }

            public bool IsGreen => Close > Open;
        }

        private class GreenWeekResult
        {
            public string InstrumentationKey { get; set; }
            public string StockName { get; set; }
            public DateTime StartWeek { get; set; }
            public DateTime EndWeek { get; set; }
        }
    }
}
