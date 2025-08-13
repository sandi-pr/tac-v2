using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class ReportContext
    {
        public List<Control> Controls { get; set; } = new List<Control>();

        public Control AddControl(string name, object value, Control.Types type, string icon=null,string help = null, List<ListItem> items = null)
        {
            var ret = new Control() { Name = name,Help = help, Icon = icon,Value = value,Type = type, Items = items ??  new List<ListItem>() };
            ret.ShouldShow = (x) => { return true; };
            Controls.Add(ret);
            return ret;
        }

        public Control GetControl(string name)
        {
            return Controls.FirstOrDefault(f => f.Name == name);
        }

        public T GetValue<T>(string name)
        {
            var ret = Controls.FirstOrDefault(f => f.Name == name)?.Value;
            if (ret is ListItem) { return (T)(ret as ListItem).Value; }
            return (T)ret;
        }

        public class Control
        {
            public string Name { get; set; }
            public string Icon { get; set; }
            public string Help { get; set; }
            public object Value { get; set; }
            public List<ListItem> Items { get; set; }
            public Func<ReportContext, bool> ShouldShow { get; set; }
            public Types Type { get; set; }
            public enum Types
            {
                Number,
                Text,
                PickList,
                Date
            }
        }
    }
    public class Report
    {
        public enum CellType
        {
            Text,
            Currency,
            Date
        }
        public Page AddPage(string name, string badge = null, Constants.Enums.ColorType color = Constants.Enums.ColorType.Danger)
        {
            var page = new Page() { Name = name, Badge = badge, BadgeColor = color };
            Pages.Add(page);
            return page;
        }

        public List<Page> Pages { get; set; } = new List<Page>();
        public class Page
        {
            public Row AddRow()
            {
                var row = new Row() { };
                Rows.Add(row);
                return row;
            }

            public Row AddHeader(params string[] args)
            {
                var row = new Row() { };
                Rows.Add(row);
                foreach(var para in args)
                {
                    row.AddCell(para, "#34495e", true,false, "#ffffff");
                }
                return row;
            }
            public List<Row> Rows { get; set; } = new List<Row>();
            public string Badge { get; set; }
            public Constants.Enums.ColorType BadgeColor { get; set; }
            public string Name { get; set; }

            public class Row
            {
                public Column AddCell(object value, string color = null, bool bold = false, bool italic = false, string textColor = null)
                {
                    var cell = new Column() { Text = value?.ToString() ?? "", Color = color, Bold = bold, Italic = italic, TextColor = textColor };
                    Columns.Add(cell);
                    return cell;
                }
                public Column AddLinkCell(object value, string url,string help, string color = null, bool bold = false, bool italic = false, string textColor = null)
                {
                    var cell = new Column() { Text = value?.ToString() ?? "", Color = color, Bold = bold, Italic = italic, Hyperlink = url, Help = help, TextColor = textColor };
                    Columns.Add(cell);
                    return cell;
                }
                public Column AddDateCell(DateTime? value, string color = null, bool bold = false, bool italic = false, string textColor = null)
                {
                    var cell = new Column() { Text = value?.ToString() ?? "", Color = color, Bold = bold, Italic = italic, TextColor = textColor };
                    cell.Type = CellType.Date;
                    Columns.Add(cell);
                    return cell;
                }
                public Column AddCurrencyCell(decimal? value, string color = null, bool bold = false, bool italic = false, string textColor = null)
                {
                    var cell = new Column() { Text = value?.ToString() ?? "", Color = color, Bold = bold, Italic = italic, TextColor = textColor };
                    Columns.Add(cell);
                    cell.Type = CellType.Currency;
                    return cell;
                }
                public List<Column> Columns { get; set; } = new List<Column>();
                public class Column
                {
                    public string Text { get; set; }
                    public string Color { get; set; }
                    public bool Bold { get; set; }
                    public bool Italic { get; set; }
                    public string Hyperlink { get; set; }
                    public CellType Type { get; set; }
                    public string Help { get;  set; }
                    public string TextColor { get; set; }
                }
            }
        }
    }
}
