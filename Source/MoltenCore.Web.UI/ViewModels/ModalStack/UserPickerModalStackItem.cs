using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL;
using MoltenCore.Data.DTO.Users;
using System.Linq;
using MoltenCore.Logic;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class UserPickerModalStackItem : ModalStackItem
    {
        public UserPickerModalStackItem(string title, List<DBUser> users, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Model.Color = color;
            Model.Location = location;
            Model.Size = size;
            Model.Title = title;
            Model.Cancel = cancel;
            ShowConfirmButton = false;
            Model.Users = users.Select(s => s.ToModel()).ToList();
            LoadInteractionUIValues(Model);
        }
        public UserPickerModel Model { get; set; } = new UserPickerModel();
        public override ColorType ConfirmColor => Model.ConfirmColor;
        public override ColorType Color => Model.Color;
        public override ColorType CancelColor => Model.CancelColor;
        public override SizeType Size => Model.Size;
        public override LocationType Location => Model.Location;
        public override string Title
        {
            get
            {
                return Model.Title;
            }
        }

        public override async Task<object> AwaitResult()
        {
            var response = await Modal.ShowForResult();
            return (response as UserPickerResponse) ?? new UserPickerResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Success = true, Result = Modal.Result };
        }

        public async Task SelectUser(User user)
        {
            Modal.Result = new UserPickerResponse(user, Model.Users.IndexOf(user));
            Modal.Finished = true;
        }
    }
}
