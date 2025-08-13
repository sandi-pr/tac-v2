using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Concurrent;  
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.SQL
{
    public class CoreCommandInterceptor : DbCommandInterceptor
    {
        static ConcurrentBag<TrackedCommand> Commands = new ConcurrentBag<TrackedCommand>();  

        public override void CommandFailed(DbCommand command, CommandErrorEventData eventData)
        {
            if (!command.CommandText.Contains("EFMigrationsHistory"))
            {
                Commands.Add(new TrackedCommand(command.CommandText, eventData.Duration, eventData.Context));
                Task.Run(delegate { CleanUp(eventData.Context); });
            }
            base.CommandFailed(command, eventData);
        }

        public override int NonQueryExecuted(DbCommand command, CommandExecutedEventData eventData, int result)
        {
            if (!command.CommandText.Contains("EFMigrationsHistory") && command.CommandText != "SELECT 1")
            {
                Commands.Add(new TrackedCommand(command.CommandText, eventData.Duration, eventData.Context));
                Task.Run(delegate { CleanUp(eventData.Context); });
            }

            return base.NonQueryExecuted(command, eventData, result);
        }

        public override DbDataReader ReaderExecuted(DbCommand command, CommandExecutedEventData eventData, DbDataReader result)
        {
            if (!command.CommandText.Contains("EFMigrationsHistory") && command.CommandText != "SELECT 1")
            {
                Commands.Add(new TrackedCommand(command.CommandText, eventData.Duration, eventData.Context));
                Task.Run(delegate { CleanUp(eventData.Context); });
            }

            return base.ReaderExecuted(command, eventData, result);
        }

        public override object ScalarExecuted(DbCommand command, CommandExecutedEventData eventData, object result)
        {
            if (!command.CommandText.Contains("EFMigrationsHistory") && command.CommandText != "SELECT 1")
            {
                Commands.Add(new TrackedCommand(command.CommandText, eventData.Duration, eventData.Context));
                Task.Run(delegate { CleanUp(eventData.Context); });
            }

            return base.ScalarExecuted(command, eventData, result);
        }

        public class TrackedCommand
        {
            public TrackedCommand(string command, TimeSpan duration, object context) 
            { 
                Duration = duration; 
                CommandText = command; 
                Created = DateTime.Now; 
                if(context is BaseDB)
                {
                    var db = context as BaseDB;
                    var types = BaseDB.DataTypes;
                    foreach(var type in types)
                    {
                        if(CommandText.Contains("IN [" + type.Name + "]"))
                        {
                            TableType = type;
                            break;
                        }
                    }
                }
            }
            public string CommandText { get; set; }
            public TimeSpan Duration { get; set; }
            public DateTime Created { get; set; }
            public Type TableType { get; set; }
        }
        public static string DBSize { get; set; } = "...";
        public static long RecordCount { get; set; } 
        public static TimeSpan Average { get; set; }
        public static TimeSpan Longest { get; set; }
        public static TimeSpan Shortest { get; set; }
        static bool Cleaning = false;
        public void CleanUp(object context)
        {
            if(!Cleaning)
            {
                Cleaning = true;
                try
                {
                    if (Commands.Count > 125)
                    {
                        var keep = Commands.ToList().OrderByDescending(s => s.Created).Take(100).ToList();
                        var longest = Commands.OrderByDescending(s => s.Duration).First().Duration;
                        if (longest > Longest) { Longest = longest; }
                        var shortest = Commands.OrderByDescending(s => s.Duration).Last().Duration;
                        if (shortest < Shortest) { Shortest = shortest; }
                        Average = TimeSpan.FromMilliseconds(keep.Average(s => s.Duration.TotalMilliseconds));
                        Commands.Clear();
                        keep.ForEach(f => Commands.Add(f));
                        if (context is BaseDB)
                        {
                            var db = context as BaseDB;
                            DBSize = Math.Round(db.GetDBSize(), 2).ToString();
                            RecordCount = db.GetRecordCount();
                        }
                    }
                }
                catch(Exception e)
                {

                }
                Cleaning = false;
            }
        }
    }
}
