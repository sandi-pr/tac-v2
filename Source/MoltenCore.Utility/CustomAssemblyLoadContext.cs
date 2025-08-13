using System;
using System.Reflection;
using System.Runtime.Loader;

namespace MoltenCore.Utility
{
    public class CustomAssemblyLoadContext : AssemblyLoadContext
    {
        public IntPtr LoadUnmanagedLibrary(string absolutePath)
        {
            return LoadUnmanagedDllFromPath(absolutePath);
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            return IntPtr.Zero; // Biar tidak resolve dari nama, hanya pakai path langsung
        }

        protected override Assembly Load(AssemblyName assemblyName)
        {
            return null; // Tidak load managed assembly
        }
    }
}
