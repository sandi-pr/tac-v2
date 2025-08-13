using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Utility;

namespace MoltenCore.Logic
{
    public static class DynamicImporter
    {
        public class Item
        {
            public int Index { get; set; }
            public List<Value> Values { get; set; } = new List<Value>(); 
        }

        public class Value
        {
            public Value(string value, List<Type> potentialtTypes = null)
            {
                Content = value;
                ConversionOptions = value.DetectPotentialTypes(potentialtTypes);
            }
            public Column Column { get; set; }
            public Extensions.ConversionResult[] ConversionOptions { get; set; }
            public string Content { get; set; }
            static Type[] NumberTypes = new Type[] { typeof(int), typeof(double), typeof(long), typeof(decimal), typeof(float), typeof(int?), typeof(double?), typeof(long?), typeof(decimal?), typeof(float?) };

            public Type DetectType()
            {
                return null;
            }

            public override string ToString()
            {
                return Column.Name + " : " + (Content ?? "NULL");
            }
        }


        public class Column
        {
            public string Name { get; set; }
            public PropertyInfo DestinationProperty { get; set; }
            public int Index { get;  set; }
            public List<Type> ConvertableTypes { get;  set; }

            public override string ToString()
            {
                return Name;
            }
        }
        public class ImportDataModel
        {
            public List<Item> Data { get; set; } = new List<Item>();
            public List<Column> Columns { get; set; } = new List<Column>();
            public List<PropertyInfo> MatchableTypeProprties { get; set; }
            public List<PropertyInfo> UnatchableTypeProprties { get; set; }
            public Type LoadedType { get; set; }

            private List<Type> UnmatchableTypes = new List<Type>() {
                typeof(GeoLocation),
                typeof(UploadedFile),
                typeof(UploadedImage),
                typeof(UploadedVideo),
                typeof(Dimensions),
            };

            private List<string> UnmatchableNames = new List<string>() {
                "Created",
                "LastUpdated",
                "Creator",
                "Id",
                "Key",
                "Ref",
                "Tenant",
                "AllTenants",
                "AssignedTo",
                "Meta"
            };

            public List<PropertyInfo> UnmatchedPoperties()
            {
                return MatchableTypeProprties?.Where(w => !Columns.Select(s => s.DestinationProperty).Contains(w)).ToList() ?? new List<PropertyInfo>();
            }

            public List<Type> ConvertableTypesForColumnData(Column column)
            {
                var fnl = new List<Type>();
                var notall = new List<Type>();
                var optionsGroups = Data.Select(s => s.Values.Where(w => w.Column == column).Select(s => s.ConversionOptions)).OrderBy(o => o.Count());
                foreach(var group in optionsGroups.ToList())
                {
                    foreach(var set in group)
                    {
                        var alreadyFound = set.Select(s => s.Type).Where(w => fnl.Contains(w));
                        var foundbutMissing = fnl.Where(w => !set.Select(s => s.Type).Contains(w));
                        fnl.AddRange(set.Select(s => s.Type).Where(w => !fnl.Contains(w)));
                        foreach(var rem in foundbutMissing.ToList())
                        {
                            notall.Add(rem);
                        }
                        foreach(var x in fnl.ToList())
                        {
                            if(!set.Select(s => s.Type).Contains(x))
                            {
                                fnl.Remove(x);
                                notall.Add(x);
                            }
                        }
                    }
                }
                fnl = fnl.Where(w => !notall.Contains(w)).ToList();
                return fnl.Distinct().ToList();
            }


            public string ColumnHelp(Column column)
            {
                var help = "Column " + (Columns.IndexOf(column) + 1) + " from your uploaded file. The column can be matched to headings of the following types ";
                var types = column.ConvertableTypes;
                help += String.Join(" , ", types.Select(s => s.Name.Split('.').Last().Replace("String", "Text").Replace("DateTime", "Date/Time").AddSpaces()));
                return help + ".";
            }

            public bool AttemptMatch(Type type)
            {
                LoadedType = type;
                MatchableTypeProprties = type.GetProperties().Where(w => w.Meta().AllowImport).Where(w => w.CanWrite).Where(w => !w.GetCustomAttributes().Where(w => w.GetType().Name.Contains("NotMapped")).Any()).Where(w => w.Meta().ShowOnInfo || w.Meta().ShowOnTable || w.Meta().ShowOnEdit || w.Meta().ShowOnCreate).ToList();
                UnatchableTypeProprties = MatchableTypeProprties.Where(w => UnmatchableTypes.Contains(w.PropertyType) || UnmatchableNames.Contains(w.Name)).ToList();
                MatchableTypeProprties = MatchableTypeProprties.Where(w => !UnatchableTypeProprties.Contains(w)).ToList();
                foreach (var prop in MatchableTypeProprties)
                {
                    var match = Columns.FirstOrDefault(w => w.Name.Replace(" ", "").ToLower() == prop.Name.ToLower());
                    if(match != null)
                    {
                        match.DestinationProperty = prop;
                    }
                }

                foreach(var col in Columns.Where(w => w.DestinationProperty != null))
                {
                    if (!col.ConvertableTypes.Contains(col.DestinationProperty.PropertyType))
                    {
                        col.DestinationProperty = null;
                    }
                }

                return !Columns.Where(w => w.DestinationProperty == null).Any();
            }

            public class ResultObject
            {
                public object Result { get; set; }
                public string Error { get; set; }
                public bool Success { get; set; }
                public DataValidator Validator { get; internal set; }
                public int BoundProperties { get; set; }
                public int DefaultProperties { get; set; }
                public bool DoNotImport { get; set; }
                public Item OriginalEntry { get; internal set; }
                public int Index { get; internal set; }
            }
            public List<ResultObject> Results { get; set; } = new List<ResultObject>();

            public static object _lock = new object();
            public int ResultCounter = 0;
            public async Task<List<ResultObject>> GenerateResults(ISessionService session)
            {
                Results = new List<ResultObject>();
                ResultCounter = 0;
                foreach (var item in Data)
                {
                    Task.Run(delegate { 
                        var ret = new ResultObject() { OriginalEntry = item, Index = Data.IndexOf(item)} ;
                        ret.Result  = Activator.CreateInstance(LoadedType);
                        ret.Validator = new DataValidator(ret.Result, session);
                        foreach (var value in item.Values.Where(w => w.Column.DestinationProperty != null))
                        {
                            try
                            {
                                var option = value.ConversionOptions.First(s => s.Type == value.Column.DestinationProperty.PropertyType);
                                value.Column.DestinationProperty.SetValue(ret.Result, option.Result);
                                ret.BoundProperties++;
                            }
                            catch { }
                        }
                        Task.Run(delegate { ret.Validator.Validate(); });
                        lock(_lock)
                        {
                            Results.Add(ret);
                            ResultCounter++;
                        }
                    });                    
                }
                while(ResultCounter < Data.Count)
                {
                    await Task.Delay(11);
                }
                return Results;
            }

            public List<dynamic> RawData { get; set; }
            public string Path { get; internal set; }
            public string Extension { get; internal set; }
            public string Status { get; set; }

            public void ParseData()
            {
                if (Extension.ToLower().EndsWith("csv"))
                {
                    Status = "Parsing CSV Data..";
                    LoadData(Utility.Csv.LoadFromCsv(Path));
                }
                else if (Extension.ToLower().EndsWith("xlsx") || Extension.ToLower().EndsWith("xls"))
                {
                    Status = "Parsing Excel Data..";
                    LoadData(Utility.Excel.LoadFromExcel(Path));
                }

            }

            public void LoadData(List<dynamic> records)
            {
                RawData = records;
                Populate();
            }

            public void Populate()
            {
                var props = new List<string>();
                var index = 0;
                foreach(var record in RawData.Cast<ExpandoObject>())
                {
                    Status = "Parsing Record " + (index + 1) + " of " + RawData.Count();
                    var dataItem = new Item() { Index = index};
                    if(props.Count == 0)
                    {
                        props = record.Select(s => s.Key).ToList();
                        Columns.AddRange(props.Select(s => new Column() { Name = s, Index = props.IndexOf(s) }));
                    }
                    foreach(var prop in props)
                    {
                        var val = new Value(record.SingleOrDefault(s => s.Key == prop).Value?.ToString(), LoadedType?.GetProperties().Select(s => s.PropertyType).Distinct().ToList()) {  Column = Columns.First(s => s.Name == prop) };
                        dataItem.Values.Add(val);
                    }
                    Data.Add(dataItem);
                    index++;
                }

                foreach(var col in Columns)
                {
                    col.ConvertableTypes = ConvertableTypesForColumnData(col);
                }
            }
        }

        public static ImportDataModel CreateImporter(string path, string ext, Type type)
        {
            var ret = new ImportDataModel() { Path = path, Extension = ext, LoadedType = type};
            
            return ret;
        }

        public static List<object> ImportData(Type importType, List<Dictionary<string,string>> items)
        {
            return null;
        }
    }
}
