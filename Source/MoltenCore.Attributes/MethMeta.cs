using System; 
using System.Collections.Concurrent; 
using System.Collections.Generic;    
using System.Reflection;   
using System.Text;

namespace MoltenCore.Attributes
{
     
    public class MethMeta : Attribute
    {
        public static ConcurrentDictionary<MethodInfo, MethMeta> MetaCache = new ConcurrentDictionary<MethodInfo, MethMeta>();
        public string Description { get; set; }
        public string Icon { get; set; }
        public string DialogueHeader { get; set; }
        public bool RequiresConfirm { get; set; }
        public string ConfirmText { get; set; }
        public MethodInfo Method { get; set; }
         
        public static object _lock = new object();

        public static MethMeta Get(MethodInfo param, bool forceReload = false)
        {
            if (!forceReload) 
            {
                if (MetaCache.ContainsKey(param)) { return MetaCache[param]; }
            }

            lock (_lock)
            {
                var attr = param.GetCustomAttribute(typeof(MethMeta), false) as MethMeta;
                if (attr == null)
                {
                    if (MetaCache.ContainsKey(param))
                    {
                        attr = MetaCache[param];
                    }
                    else
                    {
                        attr = new MethMeta();
                    }
                }

                attr.Method = param;
                MetaCache[param] = attr;

                if (String.IsNullOrEmpty(attr.Description))
                {
                    attr.Description = param.Name.AddSpaces();
                }

                if (String.IsNullOrEmpty(attr.Icon))
                {
                    attr.Icon = "fad fa-cube";
                }

                return attr;

            }
        }
    }

    public static class MethMetaMetaExtensions
    {
        public static MethMeta Meta(this MethodInfo param, bool forceReload = false)
        {
            return MethMeta.Get(param, forceReload);
        }
    }
}
