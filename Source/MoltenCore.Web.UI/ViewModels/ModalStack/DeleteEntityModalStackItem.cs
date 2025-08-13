using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Logic;
using MoltenCore.Data.SQL;
using System.Linq;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class DeleteEntityModalStackItem : ModalStackItem
    {
        public DeleteEntityModalStackItem(BaseEntity entity, ISessionService session) : base(null)
        {
            if(false)
            {
            var audit = BaseDB.AuditRelatedEntities(session.Data, entity);
            if(audit.Entities.Where(w => w.Value.Any()).Any())
            {
                MultiMode = true;
                ToDelete = audit.Entities.Where(w => w.Value.Any()).OrderBy(o => o.Key.Name).ToList();
                Text = "Are you sure you want to delete this item? this will also require deleting the following related items and cannot be undone.";
            }
            else
            {
            }

            }
                Text = "Are you sure you want to delete this item? This action cannot be undone.";

            Color = ColorType.Danger;
            ConfirmColor = ColorType.Danger;
            Size = SizeType.Small;
            Title = "Confirm Delete";
            ConfirmText = "Delete";
            Icon = WebIcon.Duotone.ExclamationTriangle;
            Entity = entity;
        }

        public bool MultiMode { get; set; }
        public List<KeyValuePair<Type, List<BaseEntity>>> ToDelete { get; }

        public DeleteEntityModalStackItem(List<BaseEntity> entity) : base(null)
        {
            Text = "Are you sure you want to delete these " + entity.Count + " items? This action cannot be undone.";
            Color = ColorType.Danger;
            ConfirmColor = ColorType.Danger;
            Size = SizeType.Small;
            Title = "Confirm Delete";
            ConfirmText = "Delete " + entity.Count;
            Icon = WebIcon.Duotone.ExclamationTriangle;
            Entities = entity;
        }

        public string Text { get; set; }
        public WebIcon Icon { get; set; }
        public BaseEntity Entity { get; set; }
        public List<BaseEntity> Entities { get; set; }


        public override async Task<object> AwaitResult()
        {
            var result = await Modal.ShowForResult();
            return result;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            if(Entity != null)
            {
                Modal.Result = true;
                await Modal.ShowLoading();
                await Entity.Logic(Modal.Session).Delete();
                await Modal.HideLoading();
                return new ModalConfirmResult() { Result = true, Success = true };
            }
            else
            {
                await Modal.ShowLoading();
                foreach(var item in Entities)
                {
                    await Modal.ShowLoading("Deleting item " + (Entities.IndexOf(item)+1) + "/" + Entities.Count);
                    await item.Logic(Modal.Session).Delete();
                }
                await Modal.HideLoading();
                Modal.Result = true;
                return new ModalConfirmResult() { Result = true, Success = true };
            }
        }
    }
}
