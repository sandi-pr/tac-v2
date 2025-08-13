using MoltenCore.Constants.Enums;
using System.Collections.Generic;

namespace MoltenCore.Data.DTO.Interactions
{
    public class SelectionSheetModel : InteractionBase
    {
        public List<ListItem> Buttons { get; set; } = new List<ListItem>();
        public SelectionSheetDisplayMode Mode { get; set; } = SelectionSheetDisplayMode.List;
    }

    public class SelectionSheetResponse
    {
        public SelectionSheetResponse(ListItem item, int index)
        {
            Item = item;
            SelectedIndex = index;
            Confirmed = true;
        }
        public SelectionSheetResponse() { }
        public ListItem Item { get; set; } = null;
        public bool Confirmed { get; set; } = false;
        public int SelectedIndex { get; set; } = -1;
    }
}
