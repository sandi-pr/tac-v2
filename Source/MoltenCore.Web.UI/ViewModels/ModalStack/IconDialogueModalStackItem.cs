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
    public class IconDialogueModalStackItem : ModalStackItem
    {
        public IconDialogueModalStackItem(string title, string text, WebIcon icon, string ok = "Ok", string cancel = "Cancel", ColorType color = ColorType.Dark) : base(null)
        {
            Dialogue.Color = color;
            //Dialogue.ConfirmColor = color;
            Dialogue.Location = LocationType.Center;
            Icon = icon;
            Dialogue.Size = SizeType.Small;
            Dialogue.Title = title;
            Dialogue.Text = text;
            Dialogue.Ok = ok;
            Dialogue.Cancel = cancel;
            LoadInteractionUIValues(Dialogue);
        }

        public DialogueModel Dialogue { get; set; } = new DialogueModel();
        public WebIcon Icon { get; set; }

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
