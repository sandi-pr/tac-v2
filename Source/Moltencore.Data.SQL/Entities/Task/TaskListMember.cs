using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.Tasks
{
    [TypeMeta(
App = "Tasks",
AutoNav = AutoNav.None,
Name = "Task List Member",
Description = "Allows users to share a task list.",
Plural = "Task List Members",
Icon = "fad fa-tasks")]
    public class TaskListMember : BaseEntity
    {
        public TaskListMember() : base()
        {

        }
        public virtual TaskList List { get; set; }
        public int Index { get; set; }
    }
}
