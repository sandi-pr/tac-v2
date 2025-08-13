using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MoltenCore.Data.SQL.Entities.Dynamic
{
    [TypeMeta(App = "Dynamic Entities", AutoNav = Constants.Enums.AutoNav.None, Name = "Dynamic App", Plural = "Dynamic Apps")]
    public class DynamicApp : BaseEntity
    {

        [MaxLength(200)]
        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit =true)]
        public string Name { get; set; }


        [MaxLength(20)]
        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true),Icon]
        public string Icon { get; set; }


        public virtual List<DynamicDefinition> Definitions { get; set; }
    }
}
