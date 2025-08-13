using System.Linq;
using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Web.UI.Components.Modals.Interactions;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class RequestImageModalStackItem : ModalStackItem
    {
        public RequestImageModalStackItem(string title, string text, string button = "Ok", string cancel = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Image.Color = color;
            Image.Location = location;
            Image.Size = size;
            Image.Title = title;
            Image.Text = text;
            Image.Ok = button;
            Image.Cancel = cancel;
            LoadInteractionUIValues(Image);
        }

        public RequestImageModalStackItem(RequestImageModel model) : base(model)
        {
            Image = model;
        }
        public RequestImageModel Image { get; set; } = new RequestImageModel();
        public RequestImageModalComponent View { get; set; }
        public override string Title
        {
            get
            {
                return Image.Title;
            }
        }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            return response ?? new RequestImageResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            if(View.Photo != null)
            {
                return new ModalConfirmResult() { Result = new RequestImageResponse(true) { Filename = "uploaded_image.jpg" ,ImageBase64 = View.Photo.Split(',').Last() }, Success = true };
            }
            return new ModalConfirmResult() { Result = new RequestImageResponse(false), Success = false };
        }
    }
}
