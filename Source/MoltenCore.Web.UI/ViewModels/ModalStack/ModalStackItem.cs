using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Web.UI.Components.Modals;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class ModalStackItem
    {
        public ModalStackItem(InteractionBase interaction)
        {
            LoadInteractionUIValues(interaction);
        }

        public void LoadInteractionUIValues(InteractionBase interaction)
        {
            if (interaction != null)
            {
                ConfirmColor = interaction.ConfirmColor;
                Color = interaction.Color;
                CancelColor = interaction.CancelColor;
                Size = interaction.Size;
                Location = interaction.Location;
            }
        }
        public ModalView Modal { get; set; }

        public virtual ColorType ConfirmColor { get; set; } = ColorType.Primary;
        public virtual ColorType Color { get; set; } = ColorType.Dark;
        public virtual ColorType CancelColor { get; set; } = ColorType.Secondary;
        public virtual SizeType Size { get; set; } = SizeType.Large;
        public virtual LocationType Location { get; set; } = LocationType.Center;
        public virtual WebIcon Icon { get; set; } 
        public virtual string ConfirmText { get; set; } = "Ok";
        public virtual string CancelText { get; set; } = "Close";
        public virtual bool ShowCancelButton { get; set; } = true;
        public virtual bool ShowConfirmButton { get; set; } = true;
        public virtual bool HideHeader { get; set; } = false;
        public virtual bool HideFooter { get; set; } = false;
        public object Result { get; set; }
        public bool HasCompleted { get; set; }

        public virtual string Title { get; set; } = "";


        public virtual async Task<object> AwaitResult()
        {
            return null;
        }

        public virtual async Task<ModalConfirmResult> Confirmed()
        {
            return null;
        }
    }
}
