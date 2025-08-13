using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Tasks;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class TaskLogic : BaseEntityLogic<TaskListItem>
    {
        public TaskLogic(Type type) : base(type) { }

        public override void Setup()
        {

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("View Linked Entity",(session, instance) => {
                var task = instance as TaskListItem;
                return "View " + BaseDB.GetDBTypeFromName(task.ModelType).Meta().Name;
            }, WebIcon.Duotone.Browser, async (ui, instance) => {
                var task = instance as TaskListItem;
                var model = ui.Session.GetModel(task.ModelType, task.ModelId);
                await ui.EntityDetails(model);
                return new EntityActionResult(true);
            }), "Restore the task from the deleted status.", (session, y) => {
                var task = y as TaskListItem;
                if (task.ModelId != default(Guid)) { return true; }
                return false;
            });


            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Delete", WebIcon.Duotone.Trash, async (ui, instance) => {
                var task = instance as TaskListItem;
                await Delete(ui.Session, task, true);
                return new EntityActionResult(true);
            }), "Mark the task as deleted.", (session, y) => {
                var task = y as TaskListItem;
                if (task.Source == TaskListItem.TaskSource.Process) { return false; }
                if (task.Deleted) { return false; }
                if (task.Creator.Id == session.CurrentUser.Id) { return true; }
                return true;
            });
            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Restore", WebIcon.Duotone.Undo, async (ui, instance) => {
                var task = instance as TaskListItem;
                await UnDelete(ui.Session, task, true);
                return new EntityActionResult(true);
            }), "Restore the task from the deleted status.", (session, y) => {
                var task = y as TaskListItem;
                if (task.Deleted) { return true; }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Assign To", WebIcon.Duotone.UserPlus, async (ui, instance) => {
                var task = instance as TaskListItem;
                if (task.AssignedTo == null) { ui.Session.Data.Entry(task).Navigation(nameof(task.AssignedTo)); }
                var users = ui.Session.Data.SafeUsers.ToList().Where(w => w.Id != (task.AssignedTo?.Id)).ToList();
                var user = await ui.UserPicker("Assign To..", users);
                if(user.Confirmed)
                {
                    await ui.ShowLoading("Assigning..");
                    await Assign(ui.Session, instance as TaskListItem, users.First(f => f.Id == user.User.Id), true);
                    await ui.HideLoading();
                }
                return new EntityActionResult(true);
            }), "Assign the task to another user.", (session, y) => {
                var task = y as TaskListItem;
                if (task.Creator.Id == session.CurrentUser.Id) { return true; }
                if (task.AssignedTo.Id == session.CurrentUser.Id) { return true; }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Completed", WebIcon.Duotone.CheckCircle, async (ui, instance) => {
                var task = instance as TaskListItem;
                await CompleteTaskWithUI(ui, task);
                return new EntityActionResult(true);
            }), "Marks the task as completed.", (session, y) => {
                var task = y as TaskListItem;
                if (task.DependsOn == null) { session.Data.Entry(task).Navigation(nameof(task.DependsOn)); }
                if (task.DependsOn != null && !task.DependsOn.Complete) { return false; }
                if (!task.Complete) { return true; }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Un-Complete", WebIcon.Duotone.CheckCircle, async (ui, instance) => {
                var task = instance as TaskListItem;
                await ui.ShowLoading();
                await MarkAsOutstanding(ui.Session, task, true);
                await ui.HideLoading();
                return new EntityActionResult(true);
            }), "Marks the task in incomplete.", (session, y) => {
                var task = y as TaskListItem;
                if (task.Complete) {
                    if (task.CompletedBy.Id == session.CurrentUser.Id) { return true; }
                    if (task.Creator.Id == session.CurrentUser.Id) { return true; }
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Change Priority", WebIcon.Duotone.ExclamationTriangle, async (ui, instance) => {

                return new EntityActionResult(true);
            }), "DEWS", (session, y) => {
                var task = y as TaskListItem;
                return true;
            });


            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Add to My Day", WebIcon.Duotone.CalendarwithDayFocus, async (ui, instance) => {

                return new EntityActionResult(true);
            }), "DEWS", (session, y) => {
                var task = y as TaskListItem;
                return true;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Move Up", WebIcon.Duotone.chevronup, async (ui, instance) => {

                return new EntityActionResult(true);
            }), "DEWS", (session, y) => {
                var task = y as TaskListItem;
                if (task.ModelType != null) { return false; }
                return true;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Move Down", WebIcon.Duotone.chevrondown, async (ui, instance) => {

                return new EntityActionResult(true);
            }), "DEWS", (session, y) => {
                var task = y as TaskListItem;
                if (task.ModelType != null) { return false; }
                return true;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Move Top", WebIcon.Duotone.ChevronDoubleUp, async (ui, instance) => {

                return new EntityActionResult(true);
            }), "DEWS", (session, y) => {
                var task = y as TaskListItem;
                if (task.ModelType != null) { return false; }
                return true;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TaskListItem), new CoreLogic.TypeActions.EntityInstanceAction("Move Bottom", WebIcon.Duotone.ChevronDoubleDown, async (ui, instance) => {

                return new EntityActionResult(true);
            }), "DEWS", (session, y) => {
                var task = y as TaskListItem;
                if (task.ModelType != null) { return false; }
                return true;
            });
        }

        public async Task<object> CompleteTaskWithUI(IUserInteraction ui, TaskListItem task)
        {
            string completionNote = null;
            if (task.RequiesCompletionNote)
            {
                var comp = await ui.InputDialogue("completion Note", "This task requires further details on how you completed it.", "Task Details", Data.DTO.Interactions.InputDialogueInputType.MultilineText);
                if (comp.Confirmed)
                {
                    completionNote = comp.Inputs.First().GetValue<string>();
                }
                else
                {
                    return new EntityActionResult(false);
                }
            }
            await ui.ShowLoading();
            await CompletedTask(ui.Session, task, completionNote, true);
            await ui.HideLoading();
            return null;
        }
        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            var task = entity as TaskListItem;
            if (propertyName == nameof(task.Team) && task.RemindType != TaskListItem.ReminderType.Team) { return true; }
            if (propertyName == nameof(task.Group) && task.RemindType != TaskListItem.ReminderType.Group) { return true; }
            if (propertyName == nameof(task.Org) && task.RemindType != TaskListItem.ReminderType.Organisation) { return true; }
            if (propertyName == nameof(task.Department) && task.RemindType != TaskListItem.ReminderType.Department) { return true; }
            if (propertyName == nameof(task.CompletionNote) && task.CompletionNote == null) { return true; }
            if (propertyName == nameof(task.CompletedBy) && (task.CompletedBy == null)) { return true; }
            if (propertyName == nameof(task.CompletedDate) && (!task.CompletedDate.HasValue)) { return true; }
            if (propertyName == nameof(task.DependsOn) && (task.DependsOn == null)) { return true; }
            return base.PropertyIsHiden(session, entity, propertyName);
        }

        public override bool IsReadOnly(ISessionService session, BaseEntity entity)
        {
            var task = entity as TaskListItem;
            if (task.Source == TaskListItem.TaskSource.Process) { return true; }
            return base.IsReadOnly(session, entity);
        }

        public IQueryable<TaskListItem> GetAssigned(ISessionService session)
        {
            return AllTasks(session).Where(w => w.AssignedTo.Id == session.CurrentUser.Id && !w.Deleted);
        }

        public List<ProcessTaskList> GetProccessLists()
        {
            var types = TypeMeta.MetaCache.Where(w => w.Value.Tasks).ToList();
            return types.Select(s => new ProcessTaskList() { Name = s.Value.Name, Icon = s.Value.Icon, Type = s.Key.Name }).ToList();
        }

        public IQueryable<TaskListItem> GetProcessTasks(ISessionService session, string type)
        {
            return session.Data.Set<TaskListItem>().Where(w => w.List == null && w.ModelType == type).OrderBy(o => o.DueDate);
        }

        public IQueryable<TaskList> SharedLists(ISessionService session)
        {
            return session.Data.Set<TaskListMember>().Where(w => w.AssignedTo.Id == session.CurrentUser.Id && w.List.AssignedTo.Id != session.CurrentUser.Id).Select(s => s.List);
        }

        public int OutstandingTasks(ISessionService session, TaskList list)
        {
            return session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id && !w.Complete).Count();
        }

        public int OutstandingTasks(ISessionService session, string type)
        {
            return session.Data.Set<TaskListItem>().Where(w => w.ModelType == type && !w.Complete).Count();
        }

        public int AssignedTasksCount(ISessionService session)
        {
            return session.Data.Set<TaskListItem>().Count(w => w.AssignedTo.Id == session.CurrentUser.Id && !w.Complete && !w.Deleted);
        }

        public IQueryable<TaskListItem> ListTasks(ISessionService session, TaskList list)
        {
            return session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id && !w.Deleted);
        }

        public IQueryable<TaskListItem> AllTasks(ISessionService session)
        {
            return session.Data.Set<TaskListItem>().Where(w => w.Creator.Id == session.CurrentUser.Id || w.List.Members.Where(w => w.AssignedTo.Id == session.CurrentUser.Id || w.List == null).Any());
        }

        public IQueryable<TaskListItem> TodayTasks(ISessionService session)
        {
            var co = DateTime.Now.Date.AddDays(1);
            return AllTasks(session).Where(w => !w.Complete && w.DueDate < co && !w.Deleted);
        }

        public IQueryable<TaskListItem> PriorityTasks(ISessionService session, TaskListItem.TaskPriorities priority)
        {
            return AllTasks(session).Where(w => w.Priority == priority && !w.Deleted);
        }

        public IQueryable<TaskListItem> OutstandingTasks(ISessionService session)
        {
            return AllTasks(session).Where(w => !w.Complete && !w.Deleted);
        }

        public IQueryable<TaskListItem> DeletedTasks(ISessionService session)
        {
            return session.Data.Set<TaskListItem>().Where(w => (w.Creator.Id == session.CurrentUser.Id || w.DeletedByUser.Id == session.CurrentUser.Id) && w.Deleted);
        }

        public IQueryable<TaskListItem> OverdueTasks(ISessionService session)
        {
            return AllTasks(session).Where(w => w.DueDate < DateTime.Now && !w.Complete && !w.Deleted);
        }

        public TaskListItem NewTask(ISessionService session, TaskList list, string info, bool save = true)
        {
            var task = new TaskListItem() { List = list, TaskName = info };
            session.Data.Set<TaskListItem>().Add(task);
            if (save)
            {
                session.SaveChanges();
            }
            return task;
        }

        public void ChangePriority(ISessionService session, TaskListItem item, TaskListItem.TaskPriorities priority, bool save = true)
        {
            item.Priority = priority;
            if (save)
            {
                session.SaveChanges();
            }
        }

        public async Task CompletedTask(ISessionService session, TaskListItem item, string note, bool save = true)
        {
            item.Complete = true;
            item.CompletionNote = note;
            item.CompletedBy = session.CurrentUser;
            item.CompletedDate = DateTime.Now;
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task MarkAsOutstanding(ISessionService session, TaskListItem item, bool save = true)
        {
            item.Complete = false;
            item.CompletedDate = null;
            item.CompletionNote = null;
            item.CompletedBy = null;
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task MoveUp(ISessionService session, TaskListItem item, bool save = true)
        {
            var list = session.Data.Set<TaskList>().Single(s => s.Id == item.List.Id);
            var items = session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id).ToList();
            var outstanding = items.Where(w => !w.Complete && !w.Deleted).OrderBy(o => o.Index).ToList();
            var currentIndex = outstanding.IndexOf(item);
            outstanding.ForEach(i => i.Index = outstanding.IndexOf(i));
            item.Index = currentIndex - 2;
            outstanding = outstanding.OrderBy(o => o.Index).ToList();
            outstanding.ForEach(i => i.Index = outstanding.IndexOf(i));


            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task MoveDown(ISessionService session, TaskListItem item, bool save = true)
        {
            var list = session.Data.Set<TaskList>().Single(s => s.Id == item.List.Id);
            var items = session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id).ToList();
            var outstanding = items.Where(w => !w.Complete && !w.Deleted).OrderBy(o => o.Index).ToList();
            var currentIndex = outstanding.IndexOf(item);
            outstanding.ForEach(i => i.Index = outstanding.IndexOf(i));
            item.Index = currentIndex + 2;
            outstanding = outstanding.OrderBy(o => o.Index).ToList();
            outstanding.ForEach(i => i.Index = outstanding.IndexOf(i));

            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task MoveTop(ISessionService session, TaskListItem item, bool save = true)
        {
            var list = session.Data.Set<TaskList>().Single(s => s.Id == item.List.Id);
            var items = session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id).ToList();
            var outstanding = items.Where(w => !w.Complete && !w.Deleted).ToList();
            var currentIndex = outstanding.IndexOf(item);
            outstanding.Remove(item);
            outstanding.Insert(0, item);
            outstanding.ForEach(i => i.Index = outstanding.IndexOf(i));
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task MoveBottom(ISessionService session, TaskListItem item, bool save = true)
        {
            var list = session.Data.Set<TaskList>().Single(s => s.Id == item.List.Id);
            var items = session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id).ToList();
            var outstanding = items.Where(w => !w.Complete && !w.Deleted).ToList();
            var currentIndex = outstanding.IndexOf(item);
            outstanding.Remove(item);
            outstanding.Add(item);
            outstanding.ForEach(i => i.Index = outstanding.IndexOf(i));
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task Delete(ISessionService session, TaskListItem item, bool save = true)
        {
            item.Deleted = true;
            item.DeletedByUser = session.CurrentUser;
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task UnDelete(ISessionService session, TaskListItem item, bool save = true)
        {
            item.Deleted = false;
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task Delete(ISessionService session, TaskList item, bool save = true)
        {
            await item.Logic(session).Delete();
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task AddToday(ISessionService session, TaskListItem item, bool save = true)
        {
            //item.Today = DateTime.Now.Date;
            //if (save)
            // {
            //    await session.SaveChangesAsync();
            // }
        }

        public async Task Assign(ISessionService session, TaskListItem item, DBUser user, bool save = true)
        {
            item.AssignedTo = user;
            //await user.Logic().Notify(new Guid[] { item.Id }.ToList(), session, user, "You have been assigned a new task.", "/user/tasks?task=" + item.Id, session.CurrentUser, save);
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task RemoveToday(ISessionService session, TaskListItem item, bool save = true)
        {
            //item.Today = null;
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task Move(ISessionService session, TaskListItem item, TaskList list, bool save = true)
        {
            item.List = list;

            if (save)
            {
                await session.SaveChangesAsync();
            }
        }
    }

    public class TaskListLogic : BaseEntityLogic<TaskList>
    {
        public TaskListLogic(Type type) : base(type) { }

        public override void Setup()
        {

        }

        public IQueryable<TaskList> MyLists(ISessionService session)
        {
            return session.Data.Set<TaskList>().Where(w => w.Creator.Id == session.CurrentUser.Id);
        }

        public void RemoveMember(ISessionService session, TaskList list, DBUser user, bool save = true)
        {
            if (session.Data.Set<TaskListMember>().Where(w => w.AssignedTo.Id == user.Id && w.List.Id == list.Id).Any())
            {
                session.Data.Set<TaskListMember>().RemoveRange(session.Data.Set<TaskListMember>().Where(w => w.AssignedTo.Id == user.Id && w.List.Id == list.Id));
                if (save)
                {
                    session.SaveChanges();
                }
            }
        }

        public async Task DeleteAll(ISessionService session, TaskList list, bool save = true)
        {
            var items = session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id).ToList();
            foreach (var item in items)
            {
                item.Complete = true;
                item.Deleted = true;
                item.CompletedDate = DateTime.Now;
            }
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task CompleteAll(ISessionService session, TaskList list, bool save = true)
        {
            var items = session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id).ToList();
            foreach (var item in items)
            {
                item.Complete = true;
                item.CompletedDate = DateTime.Now;
            }
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }

        public async Task IncompleteAll(ISessionService session, TaskList list, bool save = true)
        {
            var items = session.Data.Set<TaskListItem>().Where(w => w.List.Id == list.Id).ToList();
            foreach (var item in items)
            {
                item.Complete = false;
                item.CompletedDate = null;
            }
            if (save)
            {
                await session.SaveChangesAsync();
            }
        }


        public void AddMember(ISessionService session, TaskList list, DBUser user, bool save = true)
        {
            if (!session.Data.Set<TaskListMember>().Where(w => w.AssignedTo.Id == user.Id && w.List.Id == list.Id).Any())
            {
                var member = new TaskListMember() { List = list, AssignedTo = user };
                session.Data.Set<TaskListMember>().Add(member);
                if (save)
                {
                    session.SaveChanges();
                }
            }
        }

        public TaskList NewList(ISessionService session, string name, bool save = true)
        {
            var list = new TaskList() { Name = name };
            session.Data.Set<TaskList>().Add(list);
            if (save)
            {
                session.SaveChanges();
            }
            return list;
        }
    }
}
