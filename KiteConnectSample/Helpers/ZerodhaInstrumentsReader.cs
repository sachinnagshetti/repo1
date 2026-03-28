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
        static void ReadAndInsertExcelData()
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };
            // 3 months green candle pattern
            //using var reader = new StreamReader("C:\\Users\\sachi\\Downloads\\instrumentsCSVData.csv");
            var filePath = @"C:\\Users\\sachi\\Downloads\\instrumentsCSVData.csv";

            using var context = new AppDbContext();
            var lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++) // Skip header
            {
                var cols = lines[i].Split(',');

                // Create and assign manually
                var instrument = new KiteInstrument
                {
                    InstrumentToken = long.Parse(cols[0]),
                    ExchangeToken = int.Parse(cols[1]),
                    TradingSymbol = cols[2],
                    Name = cols[3],
                    LastPrice = decimal.TryParse(cols[4], out var lp) ? lp : 0,
                    Expiry = DateTime.TryParse(cols[5], out var dt) ? dt : DateTime.MinValue,
                    Strike = decimal.TryParse(cols[6], out var strike) ? strike : 0,
                    TickSize = decimal.TryParse(cols[7], out var tick) ? tick : 0,
                    LotSize = int.Parse(cols[8]),
                    InstrumentType = cols[9],
                    Segment = cols[10],
                    Exchange = cols[11]
                };

                if (!context.KiteInstruments.Any(i => i.InstrumentToken == instrument.InstrumentToken))
                {
                    context.KiteInstruments.Add(instrument);
                    context.SaveChanges(); // or batch after every 100

                }
            }

            //var package = new ExcelPackage(new FileInfo(filePath));
            //var worksheet = package.Workbook.Worksheets[0]; // Assuming data is in the first sheet

            //using (var context = new AppDbContext())
            //{
            //    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)  // Starting from row 2, assuming row 1 has column headers
            //    {
            //        var instrument = new KiteInstrument
            //        {
            //            InstrumentToken = long.Parse(worksheet.Cells[row, 1].Text),
            //            ExchangeToken = int.Parse(worksheet.Cells[row, 2].Text),
            //            TradingSymbol = worksheet.Cells[row, 3].Text,
            //            Name = worksheet.Cells[row, 4].Text,
            //            LastPrice = decimal.Parse(worksheet.Cells[row, 5].Text),
            //            Expiry = DateTime.Parse(worksheet.Cells[row, 6].Text),
            //            Strike = decimal.Parse(worksheet.Cells[row, 7].Text),
            //            TickSize = decimal.Parse(worksheet.Cells[row, 8].Text),
            //            LotSize = int.Parse(worksheet.Cells[row, 9].Text),
            //            InstrumentType = worksheet.Cells[row, 10].Text,
            //            Segment = worksheet.Cells[row, 11].Text,
            //            Exchange = worksheet.Cells[row, 12].Text
            //        };

            //        context.KiteInstruments.Add(instrument);
            //    }

            //    context.SaveChanges();
            //}

            Console.WriteLine("Data inserted successfully!");
        }

    }
}
