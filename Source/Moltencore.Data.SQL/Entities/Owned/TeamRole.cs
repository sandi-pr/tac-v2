using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [TypeMeta(AppIcon = "fad fa-angel", Attachments = false, Name = "Team Role",
              Plural = "Team Roles", AutoNav = AutoNav.None, Icon = "fad fa-angel",
              Description = "Manage team roles.")]
    
    //TODO: sandy change name table dan disesuaikan lagi
    public class TeamRole: BaseEntity
    {
        [PropMeta(Group = "Role Info", DisplayName = "Team Name", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        [Required]
        public string Name { get; set; }

        [PropMeta(Group = "Role Info", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [PropMeta(ShowOnCreate = false, ShowOnEdit = false, ShowOnTable = false)]
        public virtual Team Team { get; set; }
    }
}
