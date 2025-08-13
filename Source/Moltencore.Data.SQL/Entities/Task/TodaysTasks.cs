using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.Tasks
{
    [TypeMeta(
App = "Tasks",
AutoNav = AutoNav.None,
Name = "Todays Tasks",
Description = "Allows users to select a set of tasks to be done for the day, expires at midnight.",
Plural = "Todays Tasks",
Icon = "fad fa-tasks")]
    public class TodaysTasks : BaseEntity
    {
        public TodaysTasks() : base()
        {

        }

        public DateTime Date { get; set; }

        public string Ids { get; set; }

        public void AddTask(TaskListItem item)
        {

        }

        public void RemoveTask(TaskListItem item)
        {

        }

        public List<Guid> Tasks()
        {
            return new List<Guid>();
        }
    }
}
