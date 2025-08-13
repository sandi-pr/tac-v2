using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class DialogueModel : InteractionBase
    {
        public string Title { get; set; } = "";
        public string Icon { get; set; }
        public string Text { get; set; } = "";
        public string Ok { get; set; } = "";
        public string Cancel { get; set; } = "";
    }

    public class DialogueResponse
    {
        public bool Confirmed { get; set; }
        public DialogueResponse(bool confirm = false)
        {
            Confirmed = confirm;
        }
    }
}
