using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Constants.Enums;
using System.Linq;
using MoltenCore.Data.DTO;
using static MoltenCore.Data.SQL.Entities.System.HolidayMemberComponent;
using static MoltenCore.Data.SQL.Entities.System.WorkingHoursMemberComponent;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
    App = "System",
    AutoNav = AutoNav.None,
    Name = "Financial Year",
    Description = "Defines start and end dates of a financial year.",
    Plural = "Financial Years",
    Icon = "fad fa-calendar-alt",
    AdminType = true,
    AuditTrail = false,
    DefaultListingDisplayMode = ListingViewDisplayMode.Table,
    ShowInfoPanel = false, 
    CanBeCreated = false)]
    public class FinancialYearComponent : BaseEntity
    {
        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), ReadOnly]
        public string Name { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
    }

    [TypeMeta(
    App = "System",
    AutoNav = AutoNav.None,
    Name = "Holiday Setting",
    Description = "Defines default or custom holiday entitlements.",
    Plural = "Holiday Settings",
    Icon = "fad fa-umbrella-beach",
    AdminType = true,
    AuditTrail = false,
    DefaultListingDisplayMode = ListingViewDisplayMode.Table,
    ShowInfoPanel = false,
    CanBeCreated = false)]
    public class HolidaySettingsComponent : BaseEntity
    {
        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), CoreDictionary("Absence Type")]
        public DictionaryItem Name { get; set; }  // e.g., Default, Custom, Cuti Tahunan

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public int Amount { get; set; }  // default holiday entitlement in days

        [PropMeta(ShowOnCreate = false, ShowOnEdit = true, ShowOnTable = false)]
        public virtual List<HolidayMemberComponent> Members { get; set; } = new List<HolidayMemberComponent>();
    }

    [TypeMeta(
    App = "System",
    AutoNav = AutoNav.None,
    Name = "Holiday Member",
    Description = "Defines holiday entitlements for a specific user or group.",
    Plural = "Holiday Members",
    Icon = "fad fa-user",
    AdminType = true,
    AuditTrail = false,
    DefaultListingDisplayMode = ListingViewDisplayMode.Table,
    ShowInfoPanel = false)]
    public class HolidayMemberComponent : BaseEntity
    {
        public enum UserOrGroupType
        {
            [PropMeta(Icon = "fad fa-user")]
            Individual,
            [PropMeta(Icon = "fad fa-users")]
            Group
        }

        [Required]
        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = false)]
        public UserOrGroupType UserType { get; set; } = UserOrGroupType.Individual;

        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public virtual DBUser User { get; set; }

        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public virtual UserGroup Group { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true)]
        public int Amount { get; set; }  // Custom holiday amount for this member

        [PropMeta(ShowOnInfo = false, ShowOnEdit = false, ShowOnCreate = false, ShowOnTable = false), ReadOnly]
        public virtual HolidaySettingsComponent HolidaySettingsComponent { get; set; }
    }

    public enum DayOfWeekEnum
    {
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    }

    [TypeMeta(
    App = "System",
    AutoNav = AutoNav.None,
    Name = "Working Hours Setting",
    Description = "Defines default or custom working hours per day.",
    Plural = "Working Hours Settings",
    Icon = "fad fa-clock",
    AdminType = true,
    AuditTrail = false,
    DefaultListingDisplayMode = ListingViewDisplayMode.Table,
    ShowInfoPanel = false,
    CanBeCreated = false)]
    public class WorkingHoursComponent : BaseEntity
    {
        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), ReadOnly]
        public DayOfWeekEnum Name { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        [DataType(DataType.Time)]
        public DateTime? StartTime { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        [DataType(DataType.Time)]
        public DateTime? EndTime { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public bool IsHoliday { get; set; } = false;

        [PropMeta(ShowOnCreate = false, ShowOnEdit = true, ShowOnTable = false)]
        public virtual List<WorkingHoursMemberComponent> Members { get; set; } = new List<WorkingHoursMemberComponent>();
    }

    [TypeMeta(
    App = "System",
    AutoNav = AutoNav.None,
    Name = "Working Hours Member",
    Description = "Defines working hours for a specific user or group.",
    Plural = "Working Hours Members",
    Icon = "fad fa-clock",
    AdminType = true,
    AuditTrail = false,
    DefaultListingDisplayMode = ListingViewDisplayMode.Table,
    ShowInfoPanel = false)]
    public class WorkingHoursMemberComponent : BaseEntity
    {
        public enum UserOrGroupType
        {
            [PropMeta(Icon = "fad fa-user")]
            Individual,
            [PropMeta(Icon = "fad fa-users")]
            Group
        }

        [Required]
        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = false)]
        public UserOrGroupType UserType { get; set; } = UserOrGroupType.Individual;

        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public virtual DBUser User { get; set; }

        [PropMeta(Group = "Assignment", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public virtual UserGroup Group { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        [DataType(DataType.Time)]
        public DateTime? StartTime { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        [DataType(DataType.Time)]
        public DateTime? EndTime { get; set; }

        [Required]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public bool IsHoliday { get; set; } = false;

        [PropMeta(ShowOnInfo = false, ShowOnEdit = false, ShowOnCreate = false, ShowOnTable = false), ReadOnly]
        public virtual WorkingHoursComponent WorkingHoursComponent { get; set; }
    }
}
