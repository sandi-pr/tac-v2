using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.DTO
{
    public class GanttItem
    {
        public GanttItem(Action<GanttItem> init)
        {
            Init = init;
            Init(this);
        }


        public Action<GanttItem> Init { get; set; }
        public virtual string Name { get; set; }
        public virtual string Icon { get; set; }
        public virtual DateTime Start { get;  set; }
        public virtual DateTime End { get;  set; }
        public virtual ColorType Color { get; set; } = ColorType.Success;
        public object Context { get; set; }
        public void StartCheck(DateTime date)
        {
            if (Start == default(DateTime)) { Start = date; }
            if (date < Start) { Start = date; }
        }

        public void EndCheck(DateTime date)
        {
            if (End == default(DateTime)) { End = date; }
            if (date > End) { End = date; }
        }
        public Func<ResizeRequest, ChangeResponse> ResizeHander { get; set; }
        public Func<MoveRequest, ChangeResponse> ShiftHandler { get; set; }
        public Func<string> SizeHintHandler { get; set; }
        public bool AllowAssignment { get; set; }
        public class ResizeRequest
        {
            public object Session { get; set; }
            public object Entity { get; set; }
            public int Size { get; set; }
        }
        public class MoveRequest
        {
            public object Session { get; set; }
            public object Entity { get; set; }
            public int Offset { get; set; }
        }
        public class ChangeResponse
        {
            public bool Success { get; set; }
        }
    }

    public class GanttTask : GanttItem
    {
        public GanttTask(Action<GanttItem> init) : base(init)
        {
        }

        public List<Users.User> Users { get; set; }
        public override ColorType Color { get; set; } = ColorType.Primary;
        public Guid Id { get; set; } = Guid.NewGuid();
        public List<User> UsersList()
        {
            return Users.GroupBy(g => g.Id).Select(s => s.First()).OrderBy(o => o.DisplayName).ToList();
        }
        public List<string> UsersIds()
        {
            return UsersList().Select(s => s.Id).ToList();
        }
    }

    public class GantModel
    {
        public List<GanttProject> Projects { get; set; } = new List<GanttProject>();
        public List<DateTime> Dates { get; set; } = new List<DateTime>();
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }

        public List<User> Users()
        {
            return Projects.SelectMany(s => s.Epics).SelectMany(s => s.Milestones).SelectMany(s => s.Tasks).SelectMany(s => s.Users).GroupBy(g => g.Id).Select(s => s.First()).OrderBy(o => o.DisplayName).ToList();
        }
        public List<string> UsersIds()
        {
            return Users().Select(s => s.Id).ToList();
        }

        public void AutoSize()
        {         

            foreach(var p in Projects)
            {
                foreach(var e in p.Epics)
                {
                    foreach(var ms in e.Milestones)
                    {
                        foreach(var task in ms.Tasks)
                        {
                            p.StartCheck(task.Start);
                            p.EndCheck(task.End);

                            e.StartCheck(task.Start);
                            e.EndCheck(task.End);

                            ms.StartCheck(task.Start);
                            ms.EndCheck(task.End);
                        }
                        ms.Tasks = ms.Tasks.OrderBy(o => o.Start).ToList();
                    }
                    e.Milestones = e.Milestones.OrderBy(o => o.Start).ToList();
                }
                p.Epics = p.Epics.OrderBy(o => o.Start).ToList();
            }

            Projects = Projects.OrderBy(o => o.Start).ToList();
            Start = Projects.OrderBy(o => o.Start).First().Start.AddDays(0);
            End = Projects.OrderBy(o => o.End).Last().End.AddDays(0);
            for (DateTime date = Start; date <= End; date = date.AddDays(1))
            {
                Dates.Add(date.Date);
            }
        }
    }

    public class GanttProject : GanttItem
    {
        public GanttProject(Action<GanttItem> init) : base(init)
        {
        }
        public List<User> Users()
        {
            return Epics.SelectMany(s => s.Milestones).SelectMany(s => s.Tasks).SelectMany(s => s.Users).GroupBy(g => g.Id).Select(s => s.First()).OrderBy(o => o.DisplayName).ToList();
        }
        public List<string> UsersIds()
        {
            return Users().Select(s => s.Id).ToList();
        }
        public List<GanttEpic> Epics { get; set; } = new List<GanttEpic>();

        public override ColorType Color { get; set; } = ColorType.Success;

    }  

    public class GanttEpic : GanttItem
    {
        public GanttEpic(Action<GanttItem> init) : base(init)
        {
        }

        public List<GanttMilestone> Milestones { get; set; } = new List<GanttMilestone>();
        public override ColorType Color { get; set; } = ColorType.Purple;
        public List<User> Users()
        {
            return Milestones.SelectMany(s => s.Tasks).SelectMany(s => s.Users).GroupBy(g => g.Id).Select(s => s.First()).OrderBy(o => o.DisplayName).ToList();
        }
        public List<string> UsersIds()
        {
            return Users().Select(s => s.Id).ToList();
        }
    }

    public class GanttMilestone : GanttItem
    {
        public GanttMilestone(Action<GanttItem> init) : base(init)
        {
        }

        public override ColorType Color { get; set; } = ColorType.Warning;
        public List<GanttTask> Tasks { get; set; } = new List<GanttTask>();
        public List<User> Users()
        {
            return Tasks.SelectMany(s => s.Users).GroupBy(g => g.Id).Select(s => s.First()).OrderBy(o => o.DisplayName).ToList();
        }
        public List<string> UsersIds()
        {
            return Users().Select(s => s.Id).ToList();
        }
    }
}
