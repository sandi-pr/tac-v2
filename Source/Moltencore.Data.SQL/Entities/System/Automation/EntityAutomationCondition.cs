using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using System;
namespace MoltenCore.Data.SQL.Entities.System
{
	[TypeMeta(AutoNav = Constants.Enums.AutoNav.None, ModalFormSize = SizeType.Medium)]
	public class EntityAutomationCondition : BaseEntity
	{
		public EntityAutomationCondition() { }

		[PropMeta(ShowOnCreate = true, ShowOnEdit = false)]
		public Types Type { get; set; }
		public virtual EntityAutomation Automation { get; set; }
		public string PropertComparisonValue { get; set; }

		[ListSource]
		public string Property { get; set; }
		public PropertyConditionTypes PropertyConditionType { get; set; }



		public enum Types
        {
			[PropMeta(Icon = "fad fa-pencil")]
			PropertyValue,
			/*
			[PropMeta(Icon = "fad fa-calendar-day")]
			DayOfWeek,
			[PropMeta(Icon = "fad fa-calendar")]
			DayOfMonth,
			[PropMeta(Icon = "fad fa-users")]
			UserGroup,*/
        }
	}
}

