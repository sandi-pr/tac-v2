using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.System
{
    [SystemType,TypeMeta(ShowInfoPanel =false, AdminType = true, Icon = "far fa-users", AutoNav = AutoNav.None)]
    public class UserGroup : BaseEntity
    {
        public UserGroup() :base ()
        {
            RoleKey = "GROUP_" + Id;
            Roles = "";
            Icon = "fad fa-users";
        }

        [ReadOnly,Indexable, MaxLength(200)]
        public string RoleKey { get; set; }

        [PropMeta(Group = "Group Info", GroupIcon = "fad fa-info-circle", ShowOnCreate =true, ShowOnEdit = true, ShowOnTable = true), MaxLength(100)]
        public string Name { get; set; }
        [Icon]
        [PropMeta(Group = "Group Info", GroupIcon = "fad fa-info-circle", ShowOnCreate = true, ShowOnEdit = true), MaxLength(20)]
        public string Icon { get; set; }

        [Color]
        [PropMeta(Group = "Group Info", GroupIcon = "fad fa-info-circle", ShowOnCreate = true, ShowOnEdit = true), MaxLength(20)]
        public string Color { get; set; }

        [DataType(DataType.MultilineText)]
        [PropMeta(Group = "Group Info", GroupIcon = "fad fa-info-circle", ShowOnCreate = true, ShowOnEdit = true), MaxLength(400)]
        public string Description { get; set; }

        [MaxLength(100000)]
        public string Roles { get; set; }
    }
}
