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
    public class EditObjectModalStackItem : ModalStackItem
    {
        public EditObjectModalStackItem(object model, string fields = null,  ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Model = model;
            FormFields = fields;
            ConfirmText = "Save";
        }
        public FormViewComponent Form { get; set; }
        public object Model { get; set; } 

        public string FormFields { get; set; }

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
