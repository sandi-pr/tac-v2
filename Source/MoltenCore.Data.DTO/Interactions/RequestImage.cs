using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class RequestImageModel : InteractionBase
    {
        public string Title { get; set; } = "Pick Image";
        public string Text { get; set; } = "";
        public string Ok { get; set; } = "Confirm";
        public string Cancel { get; set; } = "Cancel";

        public int Compression { get; set; } = 80;
        public int MaxDimension { get; set; } = 1500;
        public bool RearCamera { get; set; } = true;
        public bool AskToSave { get; set; } = true;
        public bool AllowCropping { get; set; }
        public bool AllowSavedImage { get; set; } = true;
        public bool AllowCamera { get; set; } = true;
    }

    public class RequestImageResponse
    {
        public bool Confirmed { get; set; }
        public string ImageBase64 { get; set; }
        public byte[] ImagesAsBytes()
        {
            return Convert.FromBase64String(ImageBase64);
        }
        public Formats Format { get; set; }
        public string Filename { get; set; }

        public enum Formats
        {
            Png,
            Jpg,
            Svg
        }

        public RequestImageResponse(bool confirm = false)
        {
            Confirmed = confirm;
        }
    }
}
