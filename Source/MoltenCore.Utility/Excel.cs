using Syncfusion.XlsIO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Syncfusion.XlsIO;
using System.Linq;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using MoltenCore.Data.DTO;
using MoltenCore.Data;

namespace MoltenCore.Utility
{
    public class Excel
    {
        public class HtmlExcelResponse
        {
            public List<Sheet> Sheets { get; set; } = new List<Sheet>();
            public string Title { get; set; }
            public class Sheet
            {
                public string Name { get; set; }
                public string Html { get; set; }
            }
        }
        public static HtmlExcelResponse ToHtml(string filePath)
        {
            var ret = new HtmlExcelResponse() { Title = new FileInfo(filePath).Name};
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                using (FileStream inputStream = new FileStream(filePath, FileMode.Open))
                {
                    IApplication application = excelEngine.Excel;
                    IWorkbook workbook = application.Workbooks.Open(inputStream);
                        
                    foreach(var sheet in workbook.Worksheets)
                    {
                        var outTmp = Path.GetTempFileName() + Guid.NewGuid().ToString();
                        using (FileStream outStream = new FileStream(outTmp, FileMode.CreateNew))
                        {
                            sheet.SaveAsHtml(outStream, Syncfusion.XlsIO.Implementation.HtmlSaveOptions.Default);
                        }
                        ret.Sheets.Add(new HtmlExcelResponse.Sheet() { Name = sheet.Name, Html = File.ReadAllText(outTmp) });
                        File.Delete(outTmp);
                    }

                    workbook.Close();
                }
                
            }
            return ret;
        }

        public static byte[] ReportExcel(Report report)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("NDU5MTE3QDMxMzgyZTMyMmUzMGVrRHdaTDRzYWVFeUZxMDRyd1ZrOUsvZjJmMEYxM1BCN2NLR2lTYWRabzQ9;NDU5MTE4QDMxMzgyZTMyMmUzME03VVFVc0hSQ0p5ek5ZOVpBMlIwOFkrV3UwUExFaWs0bm1KNGZGSnZWLzQ9;NDU5MTE5QDMxMzgyZTMyMmUzMFpWUmxKZVp3WUZiWmZFTFBsUDhld0xSdVk2V3Z3cU81UUViUDhNT3JPS009;NDU5MTIwQDMxMzgyZTMyMmUzMEZGV2c0UHNVUWtJZTVJYmZ4ZFRzcUVSK1ZwZHFoN0h4RytPd0pOTWt6ZWs9;NDU5MTIxQDMxMzgyZTMyMmUzMFFrUXVhYXNwaWY0bVNrOUtOai8vL0h1bW9FK1BYMy8remw1Q0xtNml3SjQ9;NDU5MTIyQDMxMzgyZTMyMmUzMFhPUllnMmNDY3grUk1US1pYb3ZEQXRkSHZmQXJaQzl1R3BXS2RzSVQ0U289;NDU5MTIzQDMxMzgyZTMyMmUzMFRnVkMzOFlFYXMrbVpMVm9GMGU3SlBiUnEreEZKZWNxSm41QWhzYUFXaXM9;NDU5MTI0QDMxMzgyZTMyMmUzMGh0U1daNTRZNForWlNsdWlZKzVORjRDT1JzVTAxS3lqeXl0NU55aWV6a1E9;NDU5MTI1QDMxMzgyZTMyMmUzMFJQcWNQS0ZFSU1SOUFLZXBNc05iV3p2N0xQOXBiSXRiNnJEK0YrRGI2cm89;NT8mJyc2IWhia31hfWN9ZmZoYmF8YGJ8ampqanNiYmlmamlmanMDHmgnOzYjICo6PD0TPjZ9MDw+;NDU5MTI3QDMxMzgyZTMyMmUzMFgzcHlndHN2OFFGd3lTSXIrVVc1U0NIdGk1MEhNY3RmU2ZFa3dpWDR0cmc9");
            ExcelEngine excelEngine = new ExcelEngine();
            try
            {
                var names = report.Pages.Select(s => s.Name).ToList();
                var tnames = new List<string>();
                foreach (var name in names)
                {
                    var nn = name;
                    if (tnames.Contains(nn))
                    {
                        int i = 1;
                        while (tnames.Contains(nn))
                        {
                            i++;
                            nn = name + " " + i;
                        }
                    }
                    tnames.Add(nn);
                }
                IWorkbook workbook = excelEngine.Excel.Workbooks.Create(tnames.ToArray());

                foreach (var exportsheet in report.Pages)
                {
                    var sheet = workbook.Worksheets[report.Pages.IndexOf(exportsheet)];
                    foreach (var exportrow in exportsheet.Rows)
                    {
                        foreach (var exportCell in exportrow.Columns)
                        {
                            sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].Value = exportCell.Text;
                            if(exportCell.Color != null)
                            {
                                sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].CellStyle.Color = Syncfusion.Drawing.ColorTranslator.FromHtml(exportCell.Color);
                            }
                            if (exportCell.Bold)
                            {
                                sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].CellStyle.Font.Bold = exportCell.Bold;
                            }
                            if (exportCell.Italic)
                            {
                                sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].CellStyle.Font.Italic = exportCell.Italic;
                            }
                            if (exportCell.Type == Report.CellType.Currency)
                            {
                                sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].NumberFormat = Settings.Current().Platform.Currency + "#,##0.00";
                                try
                                {
                                    sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].Number = (double)decimal.Parse(exportCell.Text);
                                }
                                catch { }

                            }
                            if (exportCell.Hyperlink != null)
                            {
                                var color = "#3498db";
                                var range = sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1];
                                sheet.HyperLinks.Add(range, ExcelHyperLinkType.Url, exportCell.Hyperlink, exportCell.Help ?? "Open in Web Browser");
                                sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].CellStyle.Font.RGBColor = Syncfusion.Drawing.ColorTranslator.FromHtml(color);
                            }
                            if (exportCell.Color != null)
                            {
                                sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].CellStyle.Font.RGBColor = Syncfusion.Drawing.ColorTranslator.FromHtml(exportCell.TextColor);
                            }
                            if (exportCell.Type == Report.CellType.Date)
                            {
                                try
                                {
                                    var date = DateTime.Parse(exportCell.Text);
                                    sheet.Range[exportsheet.Rows.IndexOf(exportrow) + 1, exportrow.Columns.IndexOf(exportCell) + 1].DateTime = date;

                                }
                                catch { }
                            }
                        }
                    }
                    sheet.UsedRange.AutofitColumns();
                }
                var path = System.IO.Path.GetTempFileName();
                FileStream stream = new FileStream(path, FileMode.Create, FileAccess.ReadWrite);
                workbook.SaveAs(stream, ExcelSaveType.SaveAsXLS);
                stream.Dispose();
                var bytes = System.IO.File.ReadAllBytes(path);
                System.IO.File.Delete(path);
                return bytes;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public static byte[] ToExcel(List<object> objects)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjkwNzAyQDMxMzgyZTMyMmUzMGdUYkQxbVJKME9scjZTWHNxUnJ2Q0Z6aEh4T0RYUXRmKzcxR0JQWDN6MWc9");
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Excel2013;
                IWorkbook workbook = application.Workbooks.Create(1);
                IWorksheet worksheet = workbook.Worksheets[0];

                worksheet.ImportData(objects, 1, 1, true);

                worksheet.UsedRange.AutofitColumns();

                //Save the file in the given path
                var savePath = Path.GetTempPath() + Guid.NewGuid().ToString() + "_PDF.pdf";
                Stream excelStream = File.Create(savePath);
                workbook.SaveAs(excelStream);
                excelStream.Dispose();
                var ret = System.IO.File.ReadAllBytes(savePath);
                File.Delete(savePath);
                return ret;
            }
        }

        public static List<OutputValue> GetComputedValues(string spreadsheetPath, List<InputChange> inputs, List<OutputValue> outputs)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjkwNzAyQDMxMzgyZTMyMmUzMGdUYkQxbVJKME9scjZTWHNxUnJ2Q0Z6aEh4T0RYUXRmKzcxR0JQWDN6MWc9");
            ExcelEngine excelEngine = new ExcelEngine();

            //Loads or open an existing workbook through Open method of IWorkbooks
            FileStream inputStream = new FileStream(spreadsheetPath, FileMode.Open);
            IWorkbook workbook = excelEngine.Excel.Workbooks.Open(inputStream,ExcelOpenType.Automatic);
            workbook.CalculationOptions.CalculationMode = ExcelCalculationMode.Automatic;
            workbook.CalculationOptions.RecalcOnSave = true;

            foreach (var input in inputs)
            {
                var sheet = workbook.Worksheets[input.Worksheet];
                sheet.EnableSheetCalculations();
                var cell = sheet.Range[input.Cell];
                if (input.Type != InputChange.Types.String)
                {
                    cell.Value = ((double)input.GetValue()).ToString();
                }
                else 
                { 
                    cell.Value = input.GetValue()?.ToString();
                }
            }

            foreach(var output in outputs)
            {
                var sheet = workbook.Worksheets[output.Worksheet];
                sheet.EnableSheetCalculations();
                var cell = sheet.Range[output.Cell];
                output.Value = cell.CalculatedValue;
            }
            
            using FileStream fs = File.OpenWrite(Environment.CurrentDirectory + "\\output4.xls");
            {
                workbook.SaveAs(fs);
                fs.Close();
            }


            return outputs;
        }

        public static void DoIt(string path)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjkwNzAyQDMxMzgyZTMyMmUzMGdUYkQxbVJKME9scjZTWHNxUnJ2Q0Z6aEh4T0RYUXRmKzcxR0JQWDN6MWc9");
            ExcelEngine excelEngine = new ExcelEngine();

            IApplication application = excelEngine.Excel;
            application.DefaultVersion = ExcelVersion.Excel2013;
            IWorkbook workbook = application.Workbooks.Create(1);
            IWorksheet sheet = workbook.Worksheets[0];
            sheet.EnableSheetCalculations();
            //Setting values to the cells
            sheet.Range["A1"].Number = 10;
            sheet.Range["B1"].Number = 10;

            //Setting formula in the cell
            sheet.Range["C1"].Formula = "=SUM(A1,B1)";

            var val = sheet.Range["C1"].CalculatedValue;

            //Saving the workbook as stream
            FileStream stream = new FileStream(Environment.CurrentDirectory + "\\Formula.xlsx", FileMode.Create, FileAccess.ReadWrite);
            workbook.SaveAs(stream);
            stream.Dispose();
        }

        public class OutputValue
        {
            public OutputValue(int sheet, string cell, string name) { Worksheet = sheet; Cell = cell; Name = name; }
            public int Worksheet { get; set; }
            public string Cell { get; set; }
            public string Name { get; set; }
            public string Value { get; set; }
        }

            
        public class InputChange
        {
            public InputChange() { }
            public InputChange(int sheet, string cell, string value) { Worksheet = sheet; Cell = cell; StringValue = value; Type = Types.String; }
            public InputChange(int sheet, string cell, double value) { Worksheet = sheet; Cell = cell; DoubleValue = value; Type = Types.Double; }
            public InputChange(int sheet, string cell, int value) { Worksheet = sheet; Cell = cell; IntValue = value; Type = Types.Int; }
            public int Worksheet { get; set; } 
            public string Cell { get; set; }
            public string StringValue { get; set; }
            public double DoubleValue { get; set; }
            public int IntValue { get; set; }
            public Types Type { get; set; }

            public object GetValue()
            {
                switch (Type)
                {
                    case Types.Int:
                        return (double)IntValue;
                    case Types.String:
                        return StringValue;
                    case Types.Double:
                        return DoubleValue;
                }
                return null;
            }

            public enum Types
            {
                Int,
                String,
                Double
            }
        }

        public static List<dynamic> LoadFromExcel(string path)
        {
            var ret = new List<dynamic>();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                using (FileStream inputStream = new FileStream(path, FileMode.Open))
                {
                    IWorkbook workbook = excelEngine.Excel.Workbooks.Open(inputStream);
                    try
                    {
                        var sheet = workbook.Worksheets[0];
                        var cols = sheet.Columns.Length;
                        var rows = sheet.Rows.Length;
                        var headings = sheet.Rows.First().Columns.Select(s => s.Value).ToList();
                        foreach (var row in sheet.Rows.Skip(1))
                        {
                            var ob = new ExpandoObject() as IDictionary<string, object>;
                            foreach (var col in headings)
                            {
                                var index = headings.IndexOf(col);
                                var val = row.Columns[index].Value;
                                ob[col] = val;
                            }
                            ret.Add(ob);
                        }
                        workbook.Close();
                        return ret;
                    }
                    catch(Exception e)
                    {

                    }

                    workbook.Close();
                }
            }
            return ret;
        }

    }
}
