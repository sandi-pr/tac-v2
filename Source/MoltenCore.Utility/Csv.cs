using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace MoltenCore.Utility
{
    public class Csv
    {
        public static string RenderToCsv(List<object> items)
        {
            using (var writer = new StringWriter())
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(items);

                return writer.ToString();
            }
        }

        public static List<T> LoadFromCsv<T>(string path, bool ignoreVlidation = true)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture);
            if (ignoreVlidation) { config.MissingFieldFound = null; config.HeaderValidated = (x, y, z, a) => { x = true; }; }
            using (var reader = System.IO.File.OpenText(path))
            using (var csv = new CsvReader(reader, config))
            {
                var records = csv.GetRecords<T>().ToList();
                return records;
            }
        }

        public static List<dynamic> LoadFromCsv(string path, bool ignoreVlidation = true) 
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture);
            if (ignoreVlidation) { config.MissingFieldFound = null; config.HeaderValidated = (x, y, z, a) => { x = true; }; }
            using (var reader = System.IO.File.OpenText(path))
            using (var csv = new CsvReader(reader, config))
            {
                var records = csv.GetRecords<dynamic>().ToList();
                return records;
            }
        }

        public static List<object> LoadFromCsv(string path, Type type, bool ignoreVlidation = true)
        {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture);
        if (ignoreVlidation) { config.MissingFieldFound = null; config.HeaderValidated = (x, y, z, a) => { x = true; }; }
        using (var reader = System.IO.File.OpenText(path))
            using (var csv = new CsvReader(reader, config))
            {
                var records = csv.GetRecords(type).ToList();
                return records;
            }
        }
    }
}
