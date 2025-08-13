using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
    App = "System",
    AutoNav = AutoNav.None,
    Name = "Process Log",
    Description = "Used to track the Start, End and Duration of process steps.",
    Plural = "Process Logs",
    AuditTrail = false,
    Icon = "fad fa-network-wired")
]
    public class ProcessLog : BaseEntity
    {
        public ProcessLog() : base()
        {

        }

        public Guid ModelId { get; set; }
        public string ModelName { get; set; }
        public string StepName { get; set; }
        public DateTime? Started { get; set; }
        public DateTime? Finished { get; set; }
        public LogType Type { get; set; }
        public string LogNotes { get; set; }
        public enum LogType
        {
            StageChange,
            ApprovalRequested,
            Approved,
            ApprovalDeclined
        }

   
        public TimeSpan? Duration { get; set; }

        [Column(TypeName = "bigint")]
        public TimeSpan? StageDuration { get; set; }
        public bool IsCompleted { get; set; }
    }
}
