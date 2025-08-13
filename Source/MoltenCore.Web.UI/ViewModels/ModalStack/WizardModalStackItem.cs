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
    public class WizardModalStackItem : ModalStackItem
    {
        public WizardModalStackItem(WizardModel wizard) : base(null)
        {
         
        }


        public override string Title
        {
            get
            {
                return null;
            }
        }

        public override async Task<object> AwaitResult()
        {
            return null;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return null;
        }
    }
}
