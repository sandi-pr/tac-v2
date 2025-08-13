using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class AlertModel : InteractionBase
    {
        public AlertModel() { }
        public AlertModel(string title, string msg, string button = "Ok") { Title = title; Text = msg; Button = button; }
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string Button { get; set; } = "";
    }

    public class AlertResponse
    {
        public bool Confirmed { get; set; }
        public AlertResponse(bool confirm = false)
        {
            Confirmed = confirm;
        }
    }
}
