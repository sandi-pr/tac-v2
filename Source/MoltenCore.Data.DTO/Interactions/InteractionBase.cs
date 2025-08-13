using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.DTO.Interactions
{
    public class InteractionBase
    {
        public SizeType Size { get; set; } = SizeType.Default;
        public LocationType Location { get; set; } = LocationType.Center;
        public ColorType Color { get; set; } = ColorType.Dark;

        public ColorType ConfirmColor { get; set; } = ColorType.Primary;
        public string Title { get; set; }
        public ColorType CancelColor { get; set; } = ColorType.Dark;
        public string ConfirmText { get; set; } = "Ok";
        public string Cancel { get; set; } = "Cancel";

        public bool ShowCancel { get; set; } = true;
        public bool ShowConfirm { get; set; } = true;
    }
}
