using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.None,
Name = "Reminder",
            AuditTrail = false)]
    public class Reminder : BaseEntity
    {
        public Reminder() : base()
        {

        }
    }
}
