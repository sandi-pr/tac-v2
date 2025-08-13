using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class EditEntityModalStackItem : ModalStackItem
    {
        public EditEntityModalStackItem(BaseEntity model, string fields = null, bool successPopup = true, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Model = model;
            SuccessPopup = successPopup;
            FormFields = fields;
            ConfirmText = "Save";
            Size = model.GetType().Meta().ModalFormSize;
        }
        public FormViewComponent Form { get; set; }
        public BaseEntity Model { get; set; } 

        public string FormFields { get; set; }
        public bool SuccessPopup { get; set; }

        public override string Title
        {
            get
            {
                return "Edit " + Model.GetType().Meta().Name;
            }
        }

        public override async Task<object> AwaitResult()
        {
            Form.Setup(true);
            var response = await Modal.ShowForResult();
            if (response != null && SuccessPopup) { await Modal.Utility.IconAlert("Success", "Your changes have been saved!", WebIcon.Duotone.CheckCircle, "Ok", ColorType.Success); }
            await Modal.Hide();
            return response;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            var finishedSaving = false;
            var success = false;
            await Form.Save((saved) =>
            {
                success = saved;
                finishedSaving = true;
                Modal.Hide();
            });
            while(!finishedSaving)
            {
                await Task.Delay(1);
            }
            return new ModalConfirmResult() { Result = Model, Success = success };
        }
    }
}
