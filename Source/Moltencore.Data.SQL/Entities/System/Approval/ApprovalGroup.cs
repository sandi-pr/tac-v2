using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
using System.Collections.Generic;
using static MoltenCore.Data.SQL.Entities.System.EntityAutomation;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System.Approval
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.Listing,
AuditTrail = false,
        ModalFormSize = SizeType.Small,
        
Description = "Used to group different levels approval logic.",
Icon = "fad fa-user-check")]
    public class ApprovalGroup : BaseEntity
    {
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true), RequiredNonDB]
        [MaxLength(100)]
        public string Name { get; set; }
        public bool ConfirmIdentity { get; set; }
        public int Priority { get; set; }
        [PropMeta(ShowOnCreate = false)]
        public bool Status { get; set; } = true;

        [MaxLength(100)]
        public string EntityType { get; set; }

        [MaxLength(100)]
        public string StageKey { get; set; }
        [PropMeta(ShowOnCreate = true)]
        public TriggerTypes TriggerType { get; set; } = TriggerTypes.Any;

        public virtual List<ApprovalUser> Users { get; set; }
        public virtual List<ApprovalUserGroup> UserGroups { get; set; }
        public virtual List<ApprovalCondition> Conditions { get; set; }

        [MaxLength(450)]
        public string Reason { get; set; }
    }
}
