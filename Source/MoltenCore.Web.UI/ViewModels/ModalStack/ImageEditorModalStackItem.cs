using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.System;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class ImageEditorModalStackItem : ModalStackItem
    {
        public ImageAttachment Image { get; set; }

        public ImageEditorModalStackItem(ImageAttachment image) : base(null)
        {
            Image = image;
        }

        public override string Title
        {
            get
            {
                return "Edit Image";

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
            return null;
        }
    }
}
