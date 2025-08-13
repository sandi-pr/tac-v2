using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class DialogueModalStackItem : ModalStackItem
    {
        public DialogueModalStackItem(string title, string text, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Dialogue.Color = color;
            Dialogue.ConfirmColor = color;
            Dialogue.Location = LocationType.Center;
            Dialogue.Size = SizeType.Small;
            Dialogue.Title = title;
            Dialogue.Text = text;
            Dialogue.Ok = ok;
            Dialogue.Cancel = cancel;
            LoadInteractionUIValues(Dialogue);
        }

        public DialogueModel Dialogue { get; set; } = new DialogueModel();
        public override ColorType ConfirmColor => Dialogue.ConfirmColor;
        public override ColorType Color => Dialogue.Color;
        public override ColorType CancelColor => Dialogue.CancelColor;
        public override SizeType Size => Dialogue.Size;
        public override LocationType Location => Dialogue.Location;
        public override string ConfirmText => Dialogue.Ok;
        public override string CancelText => Dialogue.Cancel;

        public override string Title
        {
            get
            {
                return Dialogue.Title;
            }
        }

        public override async Task<object> AwaitResult()
        {
            try
            {
                object response = null;
                response = await Modal.ShowForResult();
                await Modal.Hide();
                return response ?? new DialogueResponse(false);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            Modal.Result = new DialogueResponse(true);
            Modal.Hide();
            return new ModalConfirmResult() { Result = Modal.Result, Success = true };
        }
    }
}
