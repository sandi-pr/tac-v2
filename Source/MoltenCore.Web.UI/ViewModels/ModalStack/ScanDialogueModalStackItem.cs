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
    public class ScanDialogueModalStackItem : ModalStackItem
    {
        public ScanDialogueModalStackItem(ScanDialogueModel model) : base(model)
        {
            Scan = model;
            Size = model.Size;
        }
        public ScanDialogueModel Scan { get; set; } = new ScanDialogueModel();
        public ScanDialogueModalComponent View { get; set; }
        public async Task Scanned(string code)
        {
            Modal.Result = new ScanDialogueResult(code,true);
            Modal.Finished = true;
        }
        public override string Title
        {
            get
            {
                return Scan.Title;
            }
        }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            return response ?? new ScanDialogueResult(null, false);
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = new ScanDialogueResult("", true), Success = true };
        }
    }
}
