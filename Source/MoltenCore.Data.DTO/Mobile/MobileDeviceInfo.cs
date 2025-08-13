using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile
{
    public class MobileDeviceInfo
    {
        public string DisplayDensity { get; set; }
        public string DisplayHeight { get; set; }
        public string DisplayWidth { get; set; }
        public string DevicePlatform { get; set; }
        public string DeviceIdiom { get; set; }
        public string DeviceType { get; set; }
        public string DeviceManufacturer { get; set; }
        public string DeviceModel { get; set; }
        public string OSVersion { get; set; }
        public string DeviceId { get; set; }

        public string Encode()
        {
            string base64Decoded = JsonConvert.SerializeObject(this);
            string base64Encoded;
            byte[] data = System.Text.ASCIIEncoding.ASCII.GetBytes(base64Decoded);
            base64Encoded = System.Convert.ToBase64String(data);
            var crypt = Encryption.Encrypt(base64Encoded);
            return crypt;
        }

        public static MobileDeviceInfo Decode(string encoded)
        {
            var crypt = Encryption.Decrypt(encoded);
            var bytes = System.Convert.FromBase64String(crypt);
            var json = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            return JsonConvert.DeserializeObject<MobileDeviceInfo>(json);
        }
    }
}
