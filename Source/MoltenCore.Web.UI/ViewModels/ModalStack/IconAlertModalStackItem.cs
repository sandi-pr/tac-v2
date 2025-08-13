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
    public class IconAlertModalStackItem : ModalStackItem
    {
        public IconAlertModalStackItem(string title, string text, WebIcon icon, string button = "Ok", ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Icon = icon;
            Alert.Color = color;
            Alert.Location = location;
            Alert.Size = SizeType.Small;
            Alert.ConfirmColor = color;
            Alert.Title = title;
            Alert.Text = text; 
            Alert.Button = button;
            ShowCancelButton = false;
            LoadInteractionUIValues(Alert);
        }
        public AlertModel Alert { get; set; } = new AlertModel();
        public WebIcon Icon { get; set; }

        public override ColorType ConfirmColor => Alert.ConfirmColor;
        public override ColorType Color => Alert.Color;
        public override ColorType CancelColor => Alert.CancelColor;
        public override SizeType Size => Alert.Size;
        public override LocationType Location => Alert.Location;
        public override string ConfirmText => Alert.Button;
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
            Task.Run(async delegate
            {
                await Task.Delay(100);
                Modal.Hide();
            });
            return new ModalConfirmResult() { Success = true, Result = new AlertResponse(true) };
        }
    }
}
