using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.System.Approval
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.Listing,
AuditTrail = false, ModalFormSize = SizeType.Small,
Description = "Used to provide approvers for different process stages.",
Icon = "fad fa-user")]
    public class ApprovalUserGroup : BaseEntity
    {
        [PropMeta(ShowOnEdit = false, ShowOnCreate = false)]
        public virtual ApprovalGroup Group { get; set; }

        [PropMeta(ShowOnEdit = true, ShowOnCreate = true), RequiredNonDB]
        public virtual UserGroup UserGroup { get; set; }
    }
}
