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
    public class EntityDetailsModalStackItem : ModalStackItem
    {
        public EntityDetailsModalStackItem(BaseEntity model, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Model = model;
            CancelText = "Cancel";
            ConfirmText = "Save & Close";
            ShowCancelButton = false;
            ShowConfirmButton = false;
            Icon = WebIcon.FromString(model.GetType().Meta().Icon);
        }
        public DetailsViewComponent Details { get; set; }
        public BaseEntity Model { get; set; } 

        public string FormFields { get; set; }
        public bool SuccessPopup { get; set; }
        public int SelectedTab { get; set; }

        public override string Title
        {
            get
            {
                return Model.GetType().Meta().Name;
            }
        }

        public override async Task<object> AwaitResult()
        {
            var response = await Modal.ShowForResult();
            await Modal.Hide();
            return response;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = Model, Success = true };
        }
    }
}
