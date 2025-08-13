using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System.Approval
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.Listing,
AuditTrail = false, ModalFormSize = SizeType.Default,
Description = "Used to define approval logic.",
Icon = "fad fa-spell-check")]
    public class ApprovalCondition : BaseEntity
    {
        public object _EntityProcess;
        [PropMeta(Group ="Comparison Type", ShowOnEdit = true, ShowOnCreate = true), RequiredNonDB]
        public PropertyClassTypes? Type { get; set; }


        [PropMeta(Group = "Comparison Type", ShowOnEdit = true, ShowOnCreate = true,DisplayName = "Property"), RequiredNonDB, Dropdown, MaxLength(100)]
        public string CustomClass { get; set; }

        [PropMeta(Group = "Comparison Type", ShowOnEdit = true, ShowOnCreate = true, DisplayName = "Type"), RequiredNonDB,ReadOnly, MaxLength(100)]
        public string PropertyTypeName { get; set; }


        [PropMeta(Group = "Comparison", ShowOnEdit = true, ShowOnCreate = true), RequiredNonDB, Dropdown, MaxLength(100)]
        public string Property { get; set; }


        [PropMeta(Group = "Comparison", ShowOnEdit = true, ShowOnCreate = true, DisplayName = "Condition"), RequiredNonDB]
        public PropertyConditionContextTypes? PropertyConditionContextType { get; set; }


        [PropMeta(Group = "Comparison", ShowOnEdit = true, ShowOnCreate = true, DisplayName = "Operator"), RequiredNonDB]
        public PropertyConditionTypes? PropertyConditionType { get; set; }


        [PropMeta(Group = "Comparison", ShowOnEdit = true, ShowOnCreate = true, DisplayName = "Value"), MaxLength(500)]
        public string PropertyComparisonValue { get; set; }


        [PropMeta(Group = "Comparison", ShowOnEdit = true, ShowOnCreate = true, DisplayName = "Value"), Dropdown, MaxLength(500)]
        public string PropertyComparisonListValue { get; set; }

        [PropMeta(Group = "Comparison", ShowOnEdit = true, ShowOnCreate = true, DisplayName = "Value"),DataType(DataType.Date)]
        public DateTime? PropertyComparisonDateValue { get; set; }



        [PropMeta(ShowOnEdit = false, ShowOnCreate = false)]
        public virtual ApprovalGroup Group { get; set; }

        public enum PropertyClassTypes
        {
            [PropMeta(Icon="fad fa-user")]
            Creator,
            [PropMeta(Icon = "fad fa-users-class")]
            CreatorGroup,
            [PropMeta(Icon = "fad fa-bullseye")]
            Entity,
            [PropMeta(Icon = "fad fa-robot")]
            ComputedValue
        }
    }
}
