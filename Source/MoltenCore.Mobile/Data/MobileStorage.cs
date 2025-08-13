using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Mobile.Data
{
    public class MobileStorage
    {
        public static void StoreData(string key, object data)
        {
            MobileSession.Current.Log("Storing Data with Key: " + key);
            string toset = null;
            if (data != null)
            {

                toset = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            }
            Xamarin.Essentials.Preferences.Set(key, toset);
        }

        public static T LoadData<T>(string key, T defaultValue)
        {
            MobileSession.Current.Log("Loading Data with Key: " + key);
            var get = Xamarin.Essentials.Preferences.Get(key, null);
            if (key == null) { return defaultValue; }
            try
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(get);
            }
            catch { return defaultValue; }
        }

        public static async Task SecureStoreData(string key, object data)
        {
            MobileLogger.Log("Storing Secure Data with Key: " + key);
            string toset = null;
            if (data != null)
            {
                toset = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                if (data is MobileSession) { (data as MobileSession).SessionSize = toset.Length; }
            }
            await Xamarin.Essentials.SecureStorage.SetAsync(key, toset);
        }

        public static async Task<T> SecureLoadData<T>(string key, T defaultValue)
        {
            MobileLogger.Log("Loading Secure Data with Key: " + key);
            var get = await Xamarin.Essentials.SecureStorage.GetAsync(key);
            if (key == null) { return defaultValue; }
            try
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(get);
            }
            catch { return defaultValue; }
        }
    }
}
