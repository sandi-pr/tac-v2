using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Web.UI.ViewContext;
using MoltenCore.Data.SQL;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class CreateUserModalStackItem : ModalStackItem
    {
        public CreateUserModalStackItem() : base(null)
        {
            Size = typeof(DBUser).Meta().ModalFormSize;
        }

        public FormViewComponent FormView { get; set; }
        FormViewContext Context { get; set; }
        public override string Title
        {
            get
            {
                return "New User";
            }
        }

        public override async Task<object> AwaitResult()
        {
            Context = new UIFactory().CreateUser(Modal.Session);
            FormView.Context = Context;
            var result = await Modal.ShowForResult();
            return result;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            var finishedSaving = false;
            var success = false;
            await FormView.Save((saved) =>
            {
                success = saved;
                finishedSaving = true;
                Modal.Hide();
            });
            while (!finishedSaving)
            {
                await Task.Delay(1);
            }
            Modal.Result = FormView.Context.Model;
            return new ModalConfirmResult() { Result = FormView.Context.Model, Success = success };
        }
    }
}
