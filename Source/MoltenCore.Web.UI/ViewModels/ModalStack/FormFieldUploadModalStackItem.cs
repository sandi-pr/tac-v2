using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Web.UI.Components.FormControls;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class FormFieldUploadModalStackItem : ModalStackItem
    {
        public FormFieldUploadModalStackItem(FileInput input) : base(null)
        {
            Input = input;
            ShowConfirmButton = false;
            CancelText = "Done";
        }
        public FileInput Input { get; set; }

        public override string Title
        {
            get
            {
                return Input.Title + " File Upload";
            }
        }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            return true;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = true, Success = true };
        }
    }
}
