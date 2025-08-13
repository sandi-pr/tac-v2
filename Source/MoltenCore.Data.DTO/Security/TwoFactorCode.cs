using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace MoltenCore.Data.DTO.Security
{
    public class TwoFactorCode
    {
        public string Code { get; set; } = GenerateKey();
        public string Random1 { get; set; } = Guid.NewGuid().ToString();
        public string Random2 { get; set; } = Guid.NewGuid().ToString();
        public string Random3 { get; set; } = Guid.NewGuid().ToString();
        public DateTime Expires { get; set; } = DateTime.Now.AddSeconds(70);

        private static string GenerateKey()
        {     
            Thread.Sleep(1);
            byte[] buffer = Guid.NewGuid().ToByteArray();
            var FormNumber = BitConverter.ToUInt32(buffer, 0) ^ BitConverter.ToUInt32(buffer, 4) ^ BitConverter.ToUInt32(buffer, 8) ^ BitConverter.ToUInt32(buffer, 12);
            return FormNumber.ToString("X");
        }

        public string Encode(string key)
        {
            string base64Decoded = JsonConvert.SerializeObject(this) + "                                                                                                                                      ";
            string base64Encoded;
            byte[] data = System.Text.ASCIIEncoding.ASCII.GetBytes(base64Decoded);
            base64Encoded = System.Convert.ToBase64String(data);
            var crypt = Encryption.Encrypt(base64Encoded, key);
            return crypt;
        }

        public static TwoFactorCode Decode(string key, string encoded)
        {
            var crypt = Encryption.Decrypt(encoded, key);
            var bytes = System.Convert.FromBase64String(crypt);
            var json = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            return JsonConvert.DeserializeObject<TwoFactorCode>(json);
        }
    }
}
