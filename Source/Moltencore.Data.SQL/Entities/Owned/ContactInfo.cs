using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]
    public class ContactInfo
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string HomePhone { get; set; }
        public string WorkPhone { get; set; }
        public string MobilePhone { get; set; }
        public string WebAddress { get; set; }
        public string TwitterAccount { get; set; }
        public string FacebookAccount { get; set; }
        public string YoutubeChannel { get; set; }
    }
}
