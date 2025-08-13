using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Mobile.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Mobile.Core.UI.Models
{
    public class Storage
    {
        public Platform CurrentPlatform { get; set; }
        public List<Platform> Platforms { get; set; } = new List<Platform>();

        static Storage _Current;
        public static Storage Current
        {
            get
            {
                if (_Current != null) { return _Current; }
                _Current = Load();
                return _Current;
            }
        }

        public void Save()
        {
            MobileStorage.StoreData("storage_data", this);
        }

        public static Storage Load()
        {
            return  MobileStorage.LoadData<Storage>("storage_data", new Storage());
        }
    }
}
