using MoltenCore.Data.DTO.Mobile;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class RequestPhotoModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string Accept { get; set; }
        public string Reject { get; set; }
        public Qualities Quality { get; set; }
        public enum Qualities
        {
            Original,
            Half,
            Quarter
        }
    }

    public class RequestPhotoResponse
    {
        public byte[] Data { get; set; }
        public bool Accepted { get; set; }
    }
}
