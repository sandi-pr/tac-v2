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
    [TypeMeta(AppIcon = "fad fa-angel", Attachments = false, Name = "Assign Role",
          Plural = "Assign Role", AutoNav = AutoNav.None, Icon = "fad fa-angel",
          Description = "Assign role to user.")]
    public class AssignRole : BaseEntity
    {
        [PropMeta(Group = "Assign role", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        [Required]
        public virtual TeamRole Role { get; set; }

        [PropMeta(Group = "Assign role", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        [Required]
        public virtual DBUser Person { get; set; }

        [PropMeta(ShowOnCreate = false, ShowOnEdit = false, ShowOnTable = false)]
        public virtual Team Team { get; set; }
    }
}
