using MoltenCore.Attributes;
using MoltenCore.Constants;
using System;
using MoltenCore.Constants.Enums;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Collections.Generic;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
        App = "System", 
        AutoNav = AutoNav.None,
        Name = "Audit Log", 
        Description ="Used to track the changes of objects as they are saved to the database.", 
        Plural = "Audit Logs", 
        AuditTrail =false,
        Icon = "fad fa-chart-line")
    ]
    public class CustomDashboard : BaseEntity
    {
        public CustomDashboard() : base() 
        {

        }

        [PropMeta(ShowOnTable = true), MaxLength(400)]
        public string Name { get; set; }

        [PropMeta(ShowOnTable = true)]
        public bool Public { get; set; }

        public string JsonData { get; set; }

        public class DashboardModel
        {
            public List<Group> Groups { get; set; } = new List<Group>();
            public class Group
            {
                public List<Column> Columns { get; set; } = new List<Column>();
                public class Column
                {
                    public int Width { get; set; }
                    public List<Widget> Widgets { get; set; } = new List<Widget>();
                    public class Widget
                    {
                        public string Type { get; set; }
                        public string Key { get; set; }
                    }
                }
            }
        }
    }
}
