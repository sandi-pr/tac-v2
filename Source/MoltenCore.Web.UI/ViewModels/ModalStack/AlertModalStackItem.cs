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
    public class AlertModalStackItem : ModalStackItem
    {
        public AlertModalStackItem(string title, string text, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Alert.Color = color;
            Alert.Location = location;
            Alert.Size = size;
            Alert.Title = title;
            Alert.Text = text;
            Alert.Button = button;
            LoadInteractionUIValues(Alert);
        }
        public AlertModel Alert { get; set; } = new AlertModel();

        public override string Title
        {
            get
            {
                return Alert.Title;
            }
        }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            return response ?? new AlertResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = new AlertResponse(true), Success = true };
        }
    }
}
