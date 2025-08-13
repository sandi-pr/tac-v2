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
    public class CommentsModalStackItem : ModalStackItem
    {
        public CommentsModalStackItem(string id, string type, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Location = location;
            Color = color;
            Type = type;
            Id = new Guid(id);
            Size = SizeType.Medium;
            ShowConfirmButton = true;
            ConfirmText = "View Details";
        }

        public string Type { get; set; }
        public Guid Id { get; set; }

        public override string Title
        {
            get
            {
                return "Comments";
            }
        }

        public override async Task<object> AwaitResult()
        {
            var res = await Modal.ShowForResult();
            return Modal.Result ?? false;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Success = true, Result = true };
        }
    }
}
