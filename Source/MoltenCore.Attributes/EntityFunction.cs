using System;
namespace MoltenCore.Attributes
{
    public class EntityFunction : Attribute
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
    }
}

