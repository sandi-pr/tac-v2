using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Mobile.Session
{
    public class MobileScheduledTask
    {
        public static List<MobileScheduledTask> Tasks = new List<MobileScheduledTask>();
        public MobileScheduledTask(string name, Action action, int seconds, bool active = true)
        {
            Name = name;
            TaskAction = action;
            Seconds = seconds;
            Active = active;
            Tasks.Add(this);
        }

        public string Name { get; set; }
        public DateTime? LastRun { get; set; }
        public Action TaskAction { get; private set; }
        public int Seconds { get; set; }
        public bool Active { get; set; }

        public void Run()
        {
            MobileSession.Current.Log("Running Scheduled Task: " + Name);
            try
            {
                TaskAction();
                MobileSession.Current.Log("Completed Scheduled Task: " + Name);
            }
            catch(Exception e)
            {
                MobileSession.Current.Log("Error Running Scheduled Task: " + Name + " Error:" + e.Message + " Trace:" + e.StackTrace + " Source:" + (e.Source ?? "NO DATA"));
            }
        }

        public bool ShouldRun
        {
            get
            {
                if (LastRun.HasValue)
                {
                    return LastRun.Value.AddSeconds(Seconds) < DateTime.Now;
                }
                return true;
            }
        }
    }
}
