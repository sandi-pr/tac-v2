using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.Tasks
{
    [TypeMeta(
App = "Tasks",
AutoNav = AutoNav.None,
Name = "Task List",
Description = "Allows users to share a messaging thread.",
Plural = "Task Lists",
Icon = "fad fa-tasks")]
    public class TaskList : BaseEntity
    {
        public TaskList() : base()
        {

        }

        [PropMeta(ShowOnCreate =true, ShowOnEdit =true, ColSpan = 12)]
        public string Name { get; set; }

        public virtual IEnumerable<TaskListMember> Members { get; set; }
        public virtual IEnumerable<TaskListItem> Tasks { get; set; }
        public DateTime LastMessageRecieved { get; set; }

        [Color]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true)]
        public string Color { get; set; }
        public int Index { get; set; }
        public bool Public { get; set; }
    }
}
