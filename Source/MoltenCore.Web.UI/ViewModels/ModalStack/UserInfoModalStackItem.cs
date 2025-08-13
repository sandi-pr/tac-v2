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

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class UserInfoModalStackItem : ModalStackItem
    {
        public UserInfoModalStackItem(DBUser user) : base(null)
        {
            User = user;
        }

        public DBUser User { get; set; }

        public override string Title
        {
            get
            {
                return User.DisplayName;
            }
        }

        public override async Task<object> AwaitResult()
        {
            return true;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = true, Success = true };
        }
    }
}
