using MoltenCore.Data.DTO.Mobile.UI.Shell;
using MoltenCore.Mobile.Data;
using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Mobile.Data
{
    public class ShellCache
    {
        private static ShellCache _Current;
        public static ShellCache Current
        {
            get
            {
                if(_Current != null)
                {
                    return _Current;
                }

                _Current = MobileStorage.LoadData<ShellCache>("ShellCache", new ShellCache());
                return _Current;
            }
        }

        public ShellNavigationContext Shell { get; set; }

        public void Save()
        {
            MobileStorage.StoreData("ShellCache", this);
        }
    }
}
