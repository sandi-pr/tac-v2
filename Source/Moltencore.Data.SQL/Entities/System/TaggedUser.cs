using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using MoltenCore.Constants.Enums;
using Microsoft.EntityFrameworkCore;

namespace MoltenCore.Data.SQL.Entities.System
{
    [SystemType,TypeMeta(ShowInfoPanel =false, AdminType = true, Icon = "fad fa-users", AutoNav = AutoNav.None)]
    [Index(nameof(ModelType), nameof(ModelId))]
    public class TaggedUser : BaseEntity
    {
        public TaggedUser() :base ()
        {

        }
        public Guid ModelId { get; set; }

        [MaxLength(100)]
        public string ModelType { get; set; }

        [MaxLength(100)]
        public string UserId { get; set; }

    }
}
