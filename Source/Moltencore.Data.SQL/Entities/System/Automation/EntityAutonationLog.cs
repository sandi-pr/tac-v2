using MoltenCore.Attributes;
using System;
namespace MoltenCore.Data.SQL.Entities.System
{
	[TypeMeta(AutoNav = Constants.Enums.AutoNav.None)]
	public class EntityAutomationLog : BaseEntity
	{
		public EntityAutomationLog() { }

		public virtual EntityAutomation Automation { get; set; }

		public virtual EntityAutomationTrigger Trigger { get; set; }

		public bool Success { get; set; }
		public TimeSpan Duration { get; set; }
		public DateTime Started { get; set; }
		public Guid? ModelId { get; set; }

	}
}

