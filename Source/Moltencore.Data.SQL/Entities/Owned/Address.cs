using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]
    public class Address
    {
        [Required,MaxLength(255)]
        public string AddressLine1 { get; set; }
        [MaxLength(255)]
        public string AddressLine2 { get; set; }
        [MaxLength(255)]
        public string AddressLine3 { get; set; }
        [Required]
        [MaxLength(255)]
        public string TownOrCity { get; set; }
        [Required]
        [MaxLength(255)]
        public string PostalCode { get; set; }

        [CoreDictionary(SystemDictionayKeys.Counties)]
        [MaxLength(255)]
        public string County { get; set; }

        [CoreDictionary(SystemDictionayKeys.Countries)]
        [Required]
        [MaxLength(255)]
        public string Country { get; set; }
    }
}
