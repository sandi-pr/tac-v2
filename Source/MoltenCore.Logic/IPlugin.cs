using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class PluginBase
    {
        public static List<PluginBase> Plugins = new List<PluginBase>();
        public static void InitPlugins()
        {
            List<Assembly> listOfAssemblies = new List<Assembly>();
            var mainAsm = Assembly.GetEntryAssembly();
            listOfAssemblies.Add(mainAsm);

            foreach (var refAsmName in mainAsm.GetReferencedAssemblies())
            {
                listOfAssemblies.Add(Assembly.Load(refAsmName));
            }

            listOfAssemblies = listOfAssemblies.OrderBy(o => o.FullName).ToList();

            var plugins = listOfAssemblies.SelectMany(s => s.DefinedTypes).Where(w => typeof(PluginBase).IsAssignableFrom(w.AsType()));
            foreach(var plugin in plugins.Where(w => w != typeof(PluginBase)))
            {
                var init = Activator.CreateInstance(plugin) as PluginBase;
                Plugins.Add(init);
                init.Init();
            }
        }
        public void RegisterPlugin() { }
        public virtual void Init()
        {

        }

        public static void RegisterPlugin(Type type)
        {

        }
    }
}
