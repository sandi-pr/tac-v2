using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile
{
    public class MobileAppInfo
    {
        public bool IsFirstLaunchEver;

        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public string AppPackage { get; set; }
        public bool DebugBuild { get; set; }
        public List<string> BuildHistory { get; set; }
        public List<string> VersionHistory { get; set; }
        public bool IsFirstLaunchForCurrentBuild { get; set; }
        public bool IsFirstLaunchForCurrentVersion { get; set; }
        public DateTime Installed { get; set; }
        public DateTime Launched { get; set; }
        public string XamarinApp { get; set; }

        public string Encode()
        {
            string base64Decoded = JsonConvert.SerializeObject(this);
            string base64Encoded;
            byte[] data = System.Text.ASCIIEncoding.ASCII.GetBytes(base64Decoded);
            base64Encoded = System.Convert.ToBase64String(data);
            var crypt = Encryption.Encrypt(base64Encoded);
            return crypt;
        }

        public static MobileAppInfo Decode(string encoded)
        {
            var crypt = Encryption.Decrypt(encoded);
            var bytes = System.Convert.FromBase64String(crypt);
            var json = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            return JsonConvert.DeserializeObject<MobileAppInfo>(json);
        }
    }
}
