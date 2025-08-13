using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;

namespace MoltenCore.Data.SQL.Entities
{
    [Owned]
    public class BaseEntityMeta
    {
        public int Version { get; set; }
        public bool Locked { get; set; }
        [MaxLength(50),Indexable]
        public string Description { get; set; }
        public DBUser LastedEditor { get; set; }
        public bool? Archived { get; set; }
    }
}
