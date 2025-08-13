using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;

namespace MoltenCore.Data.SQL.Entities.Tasks
{
    [TypeMeta(
        App = "Service Centre",
        Plural = "Tasks",
        AutoNav = AutoNav.Home,
        Name = "Task",
        Icon = "fad fa-tasks",
        Description = "Represents a single task assigned to a user via a task list",
        GranularPermissions = true,
        GlobalSearch = true
    )]
    public class TaskListItem : BaseEntity
    {
        public TaskListItem() : base()
        {

        }

        //User visible
        [PropMeta(Group = "Task Details", ShowOnTable = true, GroupIcon = "fad fa-clipboard", ShowOnCreate = true, ShowOnEdit = true, ColSpan = 12),Required]
        public string TaskName { get; set; }


        [PropMeta(Group = "Task Details", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true),DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [PropMeta(Group = "Task Details", ShowOnCreate = true, ShowOnEdit = true)]
        public bool RequiesCompletionNote { get; set; }

        [PropMeta(Group = "Task Details", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), Required]
        public TaskPriorities? Priority { get; set; }


        [PropMeta(Group = "Task Details", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), Required]
        public ReminderType? RemindType { get; set; }


        [PropMeta(Group = "Task Details", ShowOnCreate = true, ShowOnEdit = true)]
        public virtual Organisation Org { get; set; }

        //TODO: SANDY
        [PropMeta(Group = "Task Details", ShowOnCreate = true, ShowOnEdit = true)]
        public virtual Department Department { get; set; }

        [PropMeta(Group = "Task Details", ShowOnCreate = true, ShowOnEdit = true)]
        public virtual Team Team{ get; set; }

        [PropMeta(Group = "Task Details", ShowOnCreate = true, ShowOnEdit = true)]
        public virtual UserGroup Group { get; set; }

        [PropMeta(Group = "Task Details", ShowOnCreate = true, ShowOnEdit = true), ReadOnly]
        public virtual TaskListItem DependsOn { get; set; }

        [PropMeta(Group = "Task Details", ShowOnCreate = true, ShowOnEdit = true),DataType(DataType.MultilineText)]
        public string Description { get; set; }


        //Workflow completion
        public bool Complete { get; set; }

        [PropMeta(Group = "Completion Details", GroupIcon = "fad fa-check-shield", DisplayName = "Completed", ShowOnEdit = true), ReadOnly]
        public DateTime? CompletedDate { get; set; }

        [PropMeta(Group = "Completion Details", ShowOnEdit = true), ReadOnly]
        public virtual  DBUser CompletedBy { get; set; }

        [PropMeta(Group = "Completion Details", ShowOnEdit = true), DataType(DataType.MultilineText),ReadOnly]
        public string CompletionNote { get; set; }


        
        //Meta
        
        public TaskSource Source { get; set; }
        public bool Deleted { get; set; }
        public DBUser DeletedByUser { get; set; }

        public virtual TaskList List { get; set; }

        public int Index { get; set; }

        [PropMeta(), MaxLength(400)]
        public string ModelType { get; set; }

        [PropMeta()]
        public Guid ModelId { get; set; }


        public enum ReminderType
        {
            [PropMeta(Icon = "fad fa-user")]
            Personal,
            [PropMeta(Icon = "fad fa-users")]
            Team,
            [PropMeta(Icon = "fad fa-briefcase")]
            Organisation,
            [PropMeta(Icon = "fad fa-box")]
            Department,
            [PropMeta(Icon = "fad fa-users-class")]
            Group,
            [PropMeta(Icon = "fad fa-circle")]
            Process
        }

        public enum TaskPriorities
        {
            [PropMeta(Icon = "fad fa-grip-lines")]
            Low,
            [PropMeta(Icon = "fad fa-star")]
            Medium,
            [PropMeta(Icon = "fad fa-star-exclamation")]
            High,
        }

        public enum TaskSource
        {
            [PropMeta(Icon = "fad fa-edit")]
            Manual,
            [PropMeta(Icon = "fad fa-cog")]
            Process
        }

    }
}
