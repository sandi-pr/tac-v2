using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using System.Linq;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class InputDialogueModalStackItem : ModalStackItem
    {
        public InputDialogueModalStackItem(InputDialogueModel model) : base(model)
        {
            Dialogue = model;
        }

        public InputDialogueModalStackItem(string title, string text, string inputName, InputDialogueInputType type = InputDialogueInputType.Text, string placeholder = null, string defaultvalue = null, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Dialogue = new InputDialogueModel(title, text, inputName, type, placeholder, defaultvalue, ok, cancel);
            Dialogue.Color = color;
            Dialogue.Location = location;
            Dialogue.Size = size;
            Dialogue.Title = title;
            Dialogue.Text = text;
            Dialogue.Ok = ok;
            Dialogue.Cancel = cancel;
            LoadInteractionUIValues(Dialogue);
        }
        public InputDialogueModel Dialogue { get; set; } = new InputDialogueModel();

        public override string Title
        {
            get
            {
                return Dialogue?.Title;
            }
        }

        public override async Task<object> AwaitResult()
        {
            var response = await Modal.ShowForResult();
            if (response != null)
            {
                (response as InputDialogueResponse).Inputs = Dialogue.Inputs.Select(s => new InputDialogueResponse.Output() { Name = s.Name, Type = s.Type, Value = s.GetValue() }).ToList();
            }
            return (response as InputDialogueResponse) ?? new InputDialogueResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            await Task.Delay(500);
            return new ModalConfirmResult() { Success = true, Result = new InputDialogueResponse(true) };
        }
    }
}
