using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class OpenUrlModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string Accept { get; set; }
        public string Reject { get; set; }
        public bool Ask { get; set; }
        public bool Tell { get; set; }
        public string Url { get; set; }
        public bool UseWebView { get; set; }
    
    }
}
