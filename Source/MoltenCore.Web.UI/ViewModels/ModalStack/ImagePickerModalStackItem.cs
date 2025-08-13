using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using System.Linq;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class ImagePickerModalStackItem : ModalStackItem
    {
        public ImagePickerModalStackItem(string title, List<ImagePickerItem> images, int maxSelections = 1, string confirm = "Done", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            ImagePicker.Color = color;
            ImagePicker.Location = location;
            ImagePicker.Size = size;
            ImagePicker.Title = title;
            ImagePicker.Cancel = cancel;
            ImagePicker.Images = images;
            ImagePicker.MaxSelections = maxSelections;
            ImagePicker.Confirm = confirm;
            if(maxSelections == 1)
            {
                ShowConfirmButton = false;
            }
            LoadInteractionUIValues(ImagePicker);
        }
        public ImagePickerModel ImagePicker { get; set; } = new ImagePickerModel();
        public override ColorType ConfirmColor => ImagePicker.ConfirmColor;
        public override ColorType Color => ImagePicker.Color;
        public override ColorType CancelColor => ImagePicker.CancelColor;
        public override SizeType Size => ImagePicker.Size;
        public override LocationType Location => ImagePicker.Location;
        public override string CancelText => ImagePicker.Cancel;
        public override string ConfirmText => ImagePicker.Confirm;
        public override string Title
        {
            get
            {
                return ImagePicker.Title;
            }
        }

        public async Task ToggleImage(ImagePickerItem item)
        {

            if (ImagePicker.Selections.Contains(item))
            {
                ImagePicker.Selections.Remove(item);
            }
            else
            {
                if (ImagePicker.Selections.Count < ImagePicker.MaxSelections)
                {
                    ImagePicker.Selections.Add(item);
                }
            }
            Modal.Result = new ImagePickerResponse(ImagePicker.Selections.ToArray(), ImagePicker.Selections.Select(s => ImagePicker.Selections.IndexOf(s)).ToArray());
            if (ImagePicker.MaxSelections == 1 && ImagePicker.Selections.Count == 1)
            {
                Modal.Finished = true;
            }
        }

        public override async Task<object> AwaitResult()
        {
            var response = await Modal.ShowForResult();
            return (response as ImagePickerResponse) ?? new ImagePickerResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = Modal.Result, Success = true };
        }
    }
}
