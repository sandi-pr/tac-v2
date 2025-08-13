using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class RequestSignatureModel : InteractionBase
    {
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string Ok { get; set; } = "";
        public string Cancel { get; set; } = "";
    }

    public class RequestSignatureResponse
    {
        public bool Confirmed { get; set; }
        public string ImageBase64 { get; set; }
        public byte[] ImagesAsBytes()
        {
            return Convert.FromBase64String(ImageBase64);
        }

        public RequestSignatureResponse(bool confirm = false)
        {
            Confirmed = confirm;
        }
    }
}
