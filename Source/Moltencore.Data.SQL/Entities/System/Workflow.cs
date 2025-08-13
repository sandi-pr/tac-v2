using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Constants.Enums;
using System.Linq;
using MoltenCore.Data.DTO;
using MoltenCore.Constants;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Data.DTO.Users;
using Microsoft.EntityFrameworkCore;

namespace MoltenCore.Data.SQL.Entities.System
{
    public enum WorkflowType
    {
        WorkflowGroup,
        ProcessFlowBuilder,
        ApplicationProcessFlow,
        WorkflowProcessManager
    }

    [TypeMeta(
        App = "System",
        AutoNav = AutoNav.None,
        Name = "Process Flow Builder",
        Description = "Defines a process flow with steps and notifications.",
        Plural = "Process Flow Builders",
        Icon = "fad fa-project-diagram",
        AdminType = true,
        AuditTrail = false,
        DefaultListingDisplayMode = ListingViewDisplayMode.Table,
        ShowInfoPanel = false)]
    public class ProcessFlowBuilder : BaseEntity
    {
        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public string ProcessName
         {
            get => _processName;
            set
            {
                _processName = value;
                Name = value;
            }
        }
        private string _processName;

        [Required]
        [PropMeta(ShowOnCreate = false, ShowOnEdit = false, ShowOnTable = false), MaxLength(400)]
        public string Name { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), CoreDictionary("WorkflowGroup")]
        public DictionaryItem WorkflowGroup { get; set; }

        [DataType(DataType.MultilineText)]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true), MaxLength(400)]
        public string Description { get; set; }

        public virtual List<ProcessFlowBuilderItem> BuilderSteps { get; set; } = new List<ProcessFlowBuilderItem>();

        [PropMeta(ShowOnCreate = true, ShowOnEdit = false, ShowOnTable = true)]
        public bool IsJobRequest { get; set; } = false;

        [NotMapped]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = false, ShowOnTable = false)]
        public virtual DBUser PicJobRequest { get; set; }

        //[NotMapped]
        //[PropMeta(ShowOnCreate = true, ShowOnEdit = false, ShowOnTable = false)]
        //public virtual DBUser Approver { get; set; }


        //public virtual List<User> BuilderNotifications { get; set; } = new List<User>();


        //[PropMeta(ShowOnInfo = false, ShowOnEdit = false, ShowOnCreate = false, ShowOnTable = false), ReadOnly]
        //public virtual Workflow Workflow { get; set; }
    }

    [TypeMeta(
        App = "System",
        AutoNav = AutoNav.None,
        Name = "Steps",
        Description = "Defines a steps and notifications.",
        Plural = "Steps",
        Icon = "fad fa-project-diagram",
        AdminType = true,
        AuditTrail = false,
        DefaultListingDisplayMode = ListingViewDisplayMode.Table,
        ShowInfoPanel = false)]
    public class ProcessFlowBuilderItem : BaseEntity
    {
        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public string StepName { get; set; }

        public virtual List<UserOrGroup> Member { get; set; } = new List<UserOrGroup>();

        [PropMeta(ShowOnInfo = false, ShowOnEdit = false, ShowOnCreate = false, ShowOnTable = false), ReadOnly]
        public virtual ProcessFlowBuilder ProcessFlowBuilder { get; set; }
    }

    [TypeMeta(
     App = "System",
     AutoNav = AutoNav.None,
     Name = "Steps",
     Description = "Defines a steps and notifications.",
     Plural = "Steps",
     Icon = "fad fa-project-diagram",
     AdminType = true,
     AuditTrail = false,
     DefaultListingDisplayMode = ListingViewDisplayMode.Table,
     ShowInfoPanel = false)]
    public class UserOrGroup : BaseEntity
    {
        [Required]
        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = false)]
        public UserOrGroupType UserType { get; set; } = UserOrGroupType.Individual;

        [PropMeta(Group = "Role", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public ProcessRoleType ProcessRole { get; set; } = ProcessRoleType.Approvers;

        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public virtual DBUser User { get; set; }

        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public virtual UserGroup Group { get; set; }

        [PropMeta(Group = "System", ShowOnInfo = false, ShowOnEdit = false, ShowOnCreate = false, ShowOnTable = false), ReadOnly]
        public virtual ProcessFlowBuilderItem ProcessFlowBuilderItem { get; set; }

        public enum UserOrGroupType
        {
            [PropMeta(Icon = "fad fa-user")]
            Individual,
            [PropMeta(Icon = "fad fa-users")]
            Group
        }

        public enum ProcessRoleType
        {
            Approvers,
            SkipList,
            Notifications,
        }
    }


    [TypeMeta(
       App = "System",
       AutoNav = AutoNav.None,
       Name = "Process Flow Builder",
       Description = "Defines a process flow with steps and notifications.",
       Plural = "Process Flow Builders",
       Icon = "fad fa-project-diagram",
       AdminType = true,
       AuditTrail = false,
       DefaultListingDisplayMode = ListingViewDisplayMode.Table,
       ShowInfoPanel = false)]
    public class ApplicationProcessFlow : BaseEntity
    {
        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), CoreDictionary(SystemDictionayKeys.MyCentre)]
        public DictionaryItem Name { get; set; }

        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public virtual ProcessFlowBuilder Workflow { get; set; }
    }

    [TypeMeta(
        App = "System",
        AutoNav = AutoNav.None,
        Name = "Workflow Process Manager",
        Description = "Represents a specific instance of a workflow process.",
        Plural = "Workflow Process Manager",
        Icon = "fad fa-stream",
        AdminType = true,
        AuditTrail = true,
        DefaultListingDisplayMode = ListingViewDisplayMode.Table,
        ShowInfoPanel = false,
        DisableDetailsPage = true, CanBeCreated = false)]
    public class WorkflowProcessManager : BaseEntity
    {
        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = false, ShowOnTable = true), ReadOnly]
        public string Title { get; set; } 

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), CoreDictionary(SystemDictionayKeys.MyCentre)]
        public DictionaryItem Type { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = false, ShowOnTable = true), ReadOnly]
        public virtual ProcessFlowBuilder Workflow { get; set; }

        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), ReadOnly]
        public string Step { get; set; }

        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), ReadOnly]
        public string CurrentApprover { get; set; }

        [PropMeta(ShowOnCreate = false, ShowOnEdit = true, ShowOnTable = true), ReadOnly]
        public string Status { get; set; }
    }

}
