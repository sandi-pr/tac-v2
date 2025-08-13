using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class ScanDialogueModel : InteractionBase
    {
        public ScanDialogueModel() { }
        public ScanDialogueModel(string title, string text, string cancel = "Cancel")
        {
            Title = title;
            Text = text;
            Cancel = cancel;
            Size = Constants.Enums.SizeType.Small;
        }

        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string Cancel { get; set; } = "";
    }
}
