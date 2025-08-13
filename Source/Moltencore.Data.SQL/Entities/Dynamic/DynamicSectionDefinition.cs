using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using MoltenCore.Attributes;

namespace MoltenCore.Data.SQL.Entities.Dynamic
{
    [TypeMeta(App = "Dynamic Entities", AutoNav = Constants.Enums.AutoNav.None, Name = "Entity Definition", Plural = "Entity Definitions", Icon = "fad fa-layer-group")]
    public class DynamicSectionDefinition : BaseEntity
    {
        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), MaxLength(200)]
        public string Name { get; set; }

        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), Icon, MaxLength(60)]
        public string Icon { get; set; }

        [PropMeta(ShowOnTable = true, ShowOnCreate = false, ShowOnEdit = false)]
        public int DisplayOrder { get; set; }

        public virtual DynamicDefinition Definition { get; set; }
        public virtual List<DynamicPropertyDefinition> Fields { get; set; }
    }
}
