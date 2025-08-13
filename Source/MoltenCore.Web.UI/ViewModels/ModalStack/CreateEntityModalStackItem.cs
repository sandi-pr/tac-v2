using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class CreateEntityModalStackItem : ModalStackItem
    {
        public CreateEntityModalStackItem(Type type, bool successPoup = false, bool offerRedirect = false, BaseEntity parent = null) : base(null)
        {
            Type = type;
            SuccessPopup = successPoup;
            Parent = parent;
            OfferRedirect = offerRedirect;
            ConfirmText = "Create";
            CancelText = "Discard";
            Size = type.Meta().ModalFormSize;
        }


        public FormViewComponent Form { get; set; }
        public BaseEntity Parent { get; set; }
        public Type Type { get; set; } 

        public bool SuccessPopup { get; set; }
        public bool OfferRedirect { get; set; }

        public override string Title
        {
            get
            {
                return "Create " + Type.Meta().Name;
            }
        }

        public override async Task<object> AwaitResult()
        {
            Form.Setup(true);
            var response = await Modal.ShowForResult();
            return response;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            object ret = null;
            var finishedSaving = false;
            var success = false;
            await Form.Save((saved) =>
            {
                success = saved;
                    finishedSaving = true;
                if(saved)
                {
                    ret = Form.Context.Model;
                    Modal.Hide();
                }
            });
            while (!finishedSaving)
            {
                await Task.Delay(1);
            }
            return new ModalConfirmResult() { Result = ret, Success = success };
        }
    }
}
