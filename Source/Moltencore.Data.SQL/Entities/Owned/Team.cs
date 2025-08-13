using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [TypeMeta(App = "HR", AppIcon = "fad fa-angel", Attachments = false, Name = "Team",
              Plural = "Teams", AutoNav = AutoNav.Home, Icon = "fad fa-angel",
              Description = "Manage company teams and their roles.")]
    public class Team : BaseEntity
    {
        [PropMeta(Group = "Team Info", DisplayName = "Team Name", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        [Required]
        public string Name { get; set; }

        [PropMeta(Group = "Team Info", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        [Required]
        public virtual Department Department { get; set; }

        [PropMeta(Group = "Team Info", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        [Required]
        public virtual DBUser Leader { get; set; }

        [PropMeta(Group = "Team Info", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [PropMeta(ListingCounter = true)]
        public virtual List<TeamRole> Roles { get; set; }

        [PropMeta(ListingCounter = true)]
        public virtual List<AssignRole> AssignRoles { get; set; }
    }
}