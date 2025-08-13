using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using MoltenCore.Attributes;

namespace MoltenCore.Data.SQL.Entities.Dynamic
{
    [TypeMeta(App = "Dynamic Entities", AutoNav = Constants.Enums.AutoNav.None, Name = "Dynamic Entity", Plural = "Dynamic Entities", Icon = "fad fa-magic")]
    public class DynamicEntity : BaseEntity
    {
        public virtual DynamicDefinition Type { get; set; }
        public virtual List<DynamicEntityProperty> Properties { get; set; }

        [NotMapped]
        public bool HasInitialized { get; set; }

        public override string ToString()
        {
            if (Type == null) { return "Item"; }
            if(Type != null)
            {
                return Type.Name;
            }
            return base.ToString();
        }
    }
}
