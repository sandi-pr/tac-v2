using MoltenCore.Data.DTO.Mobile;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class RequestPermissionModel
    {
        public MobilePermissionTypes Permission { get; set; }
        public bool Ask { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Confirm { get; set; }
        public string Cancel { get; set; }
    }
}
