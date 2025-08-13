using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [TypeMeta(App = "HR", AppIcon = "fad fa-sitemap", Attachments = false, Name = "Department",
              Plural = "Departments", AutoNav = AutoNav.Home, Icon = "fad fa-building",
              Description = "Manage company departments and their teams.")]
    public class Department : BaseEntity
    {
        [PropMeta(Group = "Department Info", DisplayName = "Department Name", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        [Required]
        public string Name { get; set; }

        [PropMeta(Group = "Department Info", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        [Required]
        public virtual DBUser Leader { get; set; }

        [PropMeta(Group = "Department Info", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        //UNTUK TEAM DISINI 
        [PropMeta(ListingCounter = true, CanAddNav = false)]
        public virtual List<Team> Teams { get; set; }
    }
}