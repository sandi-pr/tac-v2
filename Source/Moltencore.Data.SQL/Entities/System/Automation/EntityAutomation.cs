using MoltenCore.Attributes;
using System;
using System.Collections.Generic;

namespace MoltenCore.Data.SQL.Entities.System
{
	[TypeMeta(AutoNav = Constants.Enums.AutoNav.None)]
	public class EntityAutomation : BaseEntity
	{
		public EntityAutomation() { }

		public string Name { get; set; }

		public bool Status { get; set; }

		public string ParentType { get; set; }
		public bool DynamicType { get; set; }

		public DateTime? LastRun { get; set; }
		public TriggerTypes TriggerType { get; set; }

		public virtual List<EntityAutomationAction> Actions { get; set; }
		public virtual List<EntityAutomationCondition> Conditions { get; set; }
		public virtual List<EntityAutomationTrigger> Triggers { get; set; }
		public virtual List<EntityAutomationLog> Logs { get; set; }

		public enum TriggerTypes
		{
			[PropMeta(Icon = "fad fa-list")]
			All,
			[PropMeta(Icon = "fad fa-asterisk")]
			Any
		}
	}
}