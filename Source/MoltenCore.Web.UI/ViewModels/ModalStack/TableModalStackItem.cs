using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Web.UI.Components.Core;
using System;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class TableModalStackItem : ModalStackItem
    {
        public TableModalStackItem(TableModalModel model) : base(null)
        {
            TableModal = model;
            LoadInteractionUIValues(TableModal);
        }
        public TableModalModel TableModal { get; set; } = new TableModalModel();
        public override ColorType ConfirmColor => TableModal.Color;
        public override ColorType Color => TableModal.Color;
        public override ColorType CancelColor => ColorType.Info;
        public override SizeType Size => TableModal.Size;
        public override LocationType Location => TableModal.Location;
        public override string ConfirmText => TableModal.Ok;
        public override string CancelText => TableModal.Cancel;
        public override string Title => TableModal.Title;

        public override async Task<object> AwaitResult()
        {
            try
            {
                var response = await Modal.ShowForResult();
                await Modal.Hide();
                return response ?? new TableModalResponse(false);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            Modal.Result = new TableModalResponse(true);
            await Modal.Hide();
            return new ModalConfirmResult
            {
                Result = Modal.Result,
                Success = true
            };
        }
    }
}
