using CsvHelper.Configuration;
using KiteConnectSample.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using KiteConnectSample.Models;
using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;

namespace KiteConnectSample.Helpers
{
    public class ZerodhaInstrumentsReader
    {
        public static void ReadAndInsertFromCsv(string filePath = null)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };
            if (string.IsNullOrEmpty(filePath))
                filePath = @"C:\Users\sachi\Downloads\instrumentsCSVData.csv";

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            using var context = new AppDbContext();
            List<string> lines;
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs))
            {
                lines = new List<string>();
                string line;
                while ((line = sr.ReadLine()) != null)
                    lines.Add(line);
            }
            int inserted = 0, skipped = 0, total = lines.Count - 1;

            Console.WriteLine($"Reading {total} instruments from: {filePath}");

            // Load existing tokens into a HashSet for fast lookup
            var existingTokens = new HashSet<long>(context.KiteInstruments.Select(x => x.InstrumentToken));
            Console.WriteLine($"  {existingTokens.Count} instruments already in DB.");

            var batch = new List<KiteInstrument>();
            const int batchSize = 500;

            for (int i = 1; i < lines.Count; i++) // Skip header
            {
                try
                {
                    var cols = lines[i].Split(',');
                    if (cols.Length < 12) continue;

                    var token = long.Parse(cols[0]);
                    if (existingTokens.Contains(token))
                    {
                        skipped++;
                    }
                    else
                    {
                        var instrument = new KiteInstrument
                        {
                            InstrumentToken = token,
                            ExchangeToken = int.Parse(cols[1]),
                            TradingSymbol = cols[2],
                            Name = cols[3],
                            LastPrice = decimal.TryParse(cols[4], out var lp) ? lp : 0,
                            Expiry = DateTime.TryParse(cols[5], out var dt) ? dt : DateTime.MinValue,
                            Strike = decimal.TryParse(cols[6], out var strike) ? strike : 0,
                            TickSize = decimal.TryParse(cols[7], out var tick) ? tick : 0,
                            LotSize = int.TryParse(cols[8], out var lot) ? lot : 0,
                            InstrumentType = cols[9],
                            Segment = cols[10],
                            Exchange = cols[11]
                        };
                        batch.Add(instrument);
                        existingTokens.Add(token);
                        inserted++;

                        if (batch.Count >= batchSize)
                        {
                            context.KiteInstruments.AddRange(batch);
                            context.SaveChanges();
                            batch.Clear();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Skipping row {i}: {ex.Message}");
                }

                if (i % 5000 == 0)
                    Console.Write($"\r  Processed {i}/{total}...");
            }

            // Save remaining batch
            if (batch.Count > 0)
            {
                context.KiteInstruments.AddRange(batch);
                context.SaveChanges();
            }

            // Delete stale records not present in the CSV
            var csvTokens = new HashSet<long>();
            for (int j = 1; j < lines.Count; j++)
            {
                var cols = lines[j].Split(',');
                if (cols.Length > 0 && long.TryParse(cols[0], out var t))
                    csvTokens.Add(t);
            }

            // Load only tokens from DB to compute stale set in memory (avoids SQL timeout)
            var dbTokens = context.KiteInstruments
                .Select(x => new { x.Id, x.InstrumentToken })
                .ToList();

            var staleIds = dbTokens
                .Where(x => !csvTokens.Contains(x.InstrumentToken))
                .Select(x => x.Id)
                .ToList();

            int deletedCount = 0;
            if (staleIds.Count > 0)
            {
                Console.WriteLine($"  Removing {staleIds.Count} stale instruments not in latest CSV...");
                const int deleteBatchSize = 500;
                for (int b = 0; b < staleIds.Count; b += deleteBatchSize)
                {
                    var batchIds = staleIds.Skip(b).Take(deleteBatchSize).ToList();
                    var toRemove = context.KiteInstruments.Where(x => batchIds.Contains(x.Id)).ToList();
                    context.KiteInstruments.RemoveRange(toRemove);
                    context.SaveChanges();
                    deletedCount += toRemove.Count;
                    Console.Write($"\r  Deleted {deletedCount}/{staleIds.Count}...");
                }
                Console.WriteLine();
            }

            int finalCount = context.KiteInstruments.Count();
            Console.WriteLine($"\r  Done! Inserted: {inserted}, Skipped: {skipped}, Deleted: {deletedCount}, Total in DB: {finalCount}");
            Console.WriteLine("Data synced successfully!");
        }

    }
}
