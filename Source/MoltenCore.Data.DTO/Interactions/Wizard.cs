using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class WizardModel : InteractionBase
    {
        public string Title { get; set; } = "";
        public List<Step> Steps { get; set; } = new List<Step>();
    
        public class Step
        {
            public string Name { get; set; }
            public enum Types
            {
                Info,
                Loading,
                Form,
                SelectList,
                MultiSelectList,
                SelectGrid,
                MultiSelectGrid
            }
        }
    }

    public class WizardResponse
    {
        public bool Confirmed { get; set; }
        public WizardResponse(bool confirm = false)
        {
            Confirmed = confirm;
        }
    }
}
