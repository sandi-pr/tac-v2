using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class SelectionSheetModalStackItem : ModalStackItem
    {
        public SelectionSheetModalStackItem(string title, List<ListItem> buttons, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center, SelectionSheetDisplayMode mode = SelectionSheetDisplayMode.List) : base(null)
        {
            SelectionSheet.Color = color;
            SelectionSheet.Location = location;
            SelectionSheet.Size = size;
            SelectionSheet.Title = title;
            SelectionSheet.Cancel = cancel;
            SelectionSheet.Buttons = buttons;
            ShowConfirmButton = false;
            Mode = mode;
            LoadInteractionUIValues(SelectionSheet);
        }
        public SelectionSheetModel SelectionSheet { get; set; } = new SelectionSheetModel();
        public override ColorType ConfirmColor => SelectionSheet.ConfirmColor;
        public SelectionSheetDisplayMode Mode { get; set; }
        public override ColorType Color => SelectionSheet.Color;
        public override ColorType CancelColor => SelectionSheet.CancelColor;
        public override SizeType Size => SelectionSheet.Size;
        public override LocationType Location => SelectionSheet.Location;
        public override string CancelText => SelectionSheet.Cancel;
        public override string Title
        {
            get
            {
                return SelectionSheet.Title;
            }
        }

        public async Task SelectedSheetItem(ListItem item)
        {
            Modal.Result = new SelectionSheetResponse(item, SelectionSheet.Buttons.IndexOf(item));
            Modal.Finished = true;
        }

        public override async Task<object> AwaitResult()
        {
            var response = await Modal.ShowForResult();
            return (response as SelectionSheetResponse) ?? new SelectionSheetResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = Modal.Result, Success = true };
        }
    }
}
