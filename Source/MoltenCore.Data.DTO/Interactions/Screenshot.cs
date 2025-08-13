using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class ScreenshotModel
    {
        public Qualities Quality { get; set; }
        public enum Qualities
        {
            Original,
            Half,
            Quarter
        }
    }
}
