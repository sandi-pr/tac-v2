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
    public class AttachmentsModalStackItem : ModalStackItem
    {
        public AttachmentsModalStackItem(string id, string type, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Location = location;
            Color = color;
            Type = type;
            Id = new Guid(id);
            Size = SizeType.Medium;
            ShowConfirmButton = false;
        }

        public string Type { get; set; }
        public Guid Id { get; set; }

        public override string Title
        {
            get
            {
                return "Attachments";
            }
        }

        public override async Task<object> AwaitResult()
        {
            await Modal.ShowForResult();
            return null;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Success = true };
        }
    }
}
