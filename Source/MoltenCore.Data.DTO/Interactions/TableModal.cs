using MoltenCore.Constants.Enums;
using System.Collections.Generic;

namespace MoltenCore.Data.DTO.Interactions
{
    public class TableModalModel : InteractionBase
    {
        public TableModalModel() { }

        public TableModalModel(string title, string text, List<TableModalColumn> columns, List<Dictionary<string, string>> rows, string ok = "Ok", string cancel = "Cancel")
        {
            Title = title;
            Text = text;
            Columns = columns;
            Rows = rows;
            Ok = ok;
            Cancel = cancel;
        }

        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public List<TableModalColumn> Columns { get; set; } = new List<TableModalColumn>();
        public List<Dictionary<string, string>> Rows { get; set; } = new List<Dictionary<string, string>>();
        public string Ok { get; set; } = "Ok";
        public string Cancel { get; set; } = "Close";
        public SizeType Size { get; set; } = SizeType.Default;
        public ColorType Color { get; set; } = ColorType.Dark;
        public LocationType Location { get; set; } = LocationType.Center;
    }

    public class TableModalColumn
    {
        public string Header { get; set; } = "";
        public string Field { get; set; } = "";
        public int? Width { get; set; }
        public string Align { get; set; } = "left";
    }

    public class TableModalResponse
    {
        public bool Confirmed { get; set; }

        public TableModalResponse(bool confirmed = false)
        {
            Confirmed = confirmed;
        }
    }
}
