using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class ToastModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string ButtonText { get; set; }
        public string ButtonUrl { get; set; }
        public int TimerSeconds { get; set; }
    }
}
