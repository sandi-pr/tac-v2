using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class ScanDialogueResult : InteractionBase
    {
        public bool Confirmed { get; set; }
        public string Result { get; set; }

        public ScanDialogueResult(string result, bool confirm)
        {
            Result = result;
            Confirmed = confirm;
        }
    }
}
