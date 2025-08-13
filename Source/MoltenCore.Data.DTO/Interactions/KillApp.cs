using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class KillAppModel
    {
        public bool Warn { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Button { get; set; }
    }
}
