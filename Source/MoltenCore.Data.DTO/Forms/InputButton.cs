using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.DTO.Forms
{
    public class InputButton
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Tooltip { get; set; }
        public string Url { get; set; }
        public string OnClick { get; set; }
        public Func<Task> Action { get; set; }
    }
}
