using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Utility
{
    public static class DynamicHelpers
    {
        public static dynamic FilteredObject(this object model, string props)
        {
            var ret = new System.Dynamic.ExpandoObject();
            foreach(var prop in props.Split(','))
            {
                try
                {
                    var property = model.GetType().GetProperty(prop);
                    object val = property.GetValue(model);
                    if (property.PropertyType.IsEnum) { val = val.ToString().AddSpaces(); }
                    if (val?.GetType().Name == "DBUser") { val = val.ToString(); }
                    if (val?.GetType().BaseType.Name == "BaseEntity") { val = val.ToString(); }
                    ret.TryAdd(prop, val);
                }
                catch(Exception e)
                {
                    ret.TryAdd(prop, null);
                }
            }
            return ret;
        }

    }
}
