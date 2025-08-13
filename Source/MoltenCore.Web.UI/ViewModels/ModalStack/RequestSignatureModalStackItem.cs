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
using System.Linq;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class RequestSignatureModalStackItem : ModalStackItem
    {
        public RequestSignatureModalStackItem(string title, string text, string button = "Ok", string cancel = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Signature.Color = color;
            Signature.Location = location;
            Signature.Size = size;
            Signature.Title = title;
            Signature.Text = text;
            Signature.Ok = button;
            Signature.Cancel = cancel;
            LoadInteractionUIValues(Signature);
        }

        public RequestSignatureModalStackItem(RequestSignatureModel model) : base(model)
        {
            Signature = model;
        }
        public RequestSignatureModel Signature { get; set; } = new RequestSignatureModel();
        public RequestSignatureModalComponent View { get; set; }

        public override string Title
        {
            get
            {
                return Signature.Title;
            }
        }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            return response ?? new RequestSignatureResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            var empty = await View.SignatureIsEmpty();
            if(empty)
            {
                View.Error = "You must sign to continue!";
                View.UpdateUI();
                return new ModalConfirmResult() { Result = new RequestSignatureResponse(true), Success = false };
            }
            var sig = await View.GetSignatureFromPad();
            sig = sig.Split(new String[] { "base64," }, StringSplitOptions.None).Last();
            return new ModalConfirmResult() { Result = new RequestSignatureResponse(true) { ImageBase64 = sig }, Success = true };
        }
    }
}
