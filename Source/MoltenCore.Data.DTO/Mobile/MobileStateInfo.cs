using MoltenCore.Data.DTO.Geo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile
{
    public class MobileStateInfo
    {
        public string DisplayOrientation { get; set; }
        public string DeviceName { get; set; }
        public string DisplayRotation { get; set; }
        public List<MobilePermissionTypes> Permissions { get; set; }
        public LatLng Location { get; set; }
        public DateTime? LocationTimestamp { get; set; }
        public IEnumerable<string> ConnectionProfiles { get; set; }
        public string NetworkAccess { get; set; }
        public double BatteryLevel { get; set; }
        public string BatteryState { get; set; }
        public string PowerSource { get; set; }

        public string CurrentPage { get; set; }
        public string CurrentTitle { get; set; }
        public string AppState { get; set; }
        public DateTime LastTouch { get; set; }
        public object SessionSize { get; set; }
        public string PushToken { get; set; }
        public DateTime? PushTokenUpdated { get; set; }

        public string Encode()
        {
            string base64Decoded = JsonConvert.SerializeObject(this);
            string base64Encoded;
            byte[] data = System.Text.ASCIIEncoding.ASCII.GetBytes(base64Decoded);
            base64Encoded = System.Convert.ToBase64String(data);
            var crypt = Encryption.Encrypt(base64Encoded);
            return crypt;
        }

        public static MobileStateInfo Decode(string encoded)
        {
            var crypt = Encryption.Decrypt(encoded);
            var bytes = System.Convert.FromBase64String(crypt);
            var json = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            return JsonConvert.DeserializeObject<MobileStateInfo>(json);
        }
    }
}
