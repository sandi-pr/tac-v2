using MoltenCore.Attributes;
using System;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System
{
	[TypeMeta(AutoNav = Constants.Enums.AutoNav.None)]
	public class EntityAutomationAction : BaseEntity
	{
		public EntityAutomationAction() { }

		public virtual EntityAutomation Automation { get; set; }

		[PropMeta(ShowOnCreate = true, ShowOnEdit = false)]
		public Types Type { get; set; }

		[PropMeta(Group = "Send Email", GroupIcon = "fad fa-mailbox", ShowOnCreate = false, ShowOnEdit = true), DataType(DataType.EmailAddress), MaxLength(200)]
		public string EmailTo { get; set; }

		[PropMeta(Group = "Send Email", GroupIcon = "fad fa-mailbox", ShowOnCreate = false, ShowOnEdit = true), MaxLength(100)]
		public string EmailSubject { get; set; }

		[PropMeta(Group = "Send Email", GroupIcon = "fad fa-mailbox", ShowOnCreate = false, ShowOnEdit = true), DataType(DataType.Html), MaxLength(8000)]
		public string EmailMessage { get; set; }



		[PropMeta(Group = "Send SMS", GroupIcon = "fad fa-sms", ShowOnCreate = false, ShowOnEdit = true), DataType(DataType.PhoneNumber), MaxLength(200)]
		public string SMSTo { get; set; }

		[PropMeta(Group = "Send SMS", GroupIcon = "fad fa-sms", ShowOnCreate = false, ShowOnEdit = true), DataType(DataType.Html), MaxLength(160)]
		public string SMSMessage { get; set; }


		[PropMeta(Group = "Send Notification", GroupIcon = "fad fa-bell", ShowOnCreate = false, ShowOnEdit = true)]
		public WebhookNotificationType NotificationTarget { get; set; }

		[PropMeta(Group = "Send Notification", GroupIcon = "fad fa-bell", ShowOnCreate = false, ShowOnEdit = true)]
		public virtual UserGroup NotificationUserGroup { get; set; }
		[PropMeta(Group = "Send Notification", GroupIcon = "fad fa-bell", ShowOnCreate = false, ShowOnEdit = true)]
		public virtual DBUser NotificationUser { get; set; }
		[PropMeta(Group = "Send Notification", GroupIcon = "fad fa-bell", ShowOnCreate = false, ShowOnEdit = true)]
		public virtual Organisation NotificationOrganisation { get; set; }

		[PropMeta(Group = "Send Notification", GroupIcon = "fad fa-bell", ShowOnCreate = false, ShowOnEdit = true, ColSpan = 12), MaxLength(100)]
		public string NotificationTitle { get; set; }

		[PropMeta(Group = "Send Notification", GroupIcon = "fad fa-bell", ShowOnCreate = false, ShowOnEdit = true),DataType(DataType.MultilineText), MaxLength(100)]
		public string NotificationMessage { get; set; }



		[PropMeta(Group = "Web Hook", GroupIcon = "fad fa-browser", ShowOnCreate = false, ShowOnEdit = true)]
		public WebhookRequestTypes WebHookRequestType { get; set; }
		[PropMeta(Group = "Web Hook", GroupIcon = "fad fa-browser", ShowOnCreate = false, ShowOnEdit = true), RequiredNonDB]
		public WebhookBodyTypes WebHookBodyType { get; set; }

		[PropMeta(Group = "Web Hook", GroupIcon = "fad fa-browser", ShowOnCreate = false, ShowOnEdit = true), MaxLength(1000)]
		public string ContentType { get; set; }

		[PropMeta(Group = "Web Hook", GroupIcon = "fad fa-browser", ShowOnCreate = false, ShowOnEdit = true, ColSpan =12), DataType(DataType.Url), MaxLength(2048),RequiredNonDB]
		public string WebHookUrl { get; set; }

		[PropMeta(Group = "Web Hook", GroupIcon = "fad fa-browser", ShowOnCreate = false, ShowOnEdit = true), DataType(DataType.MultilineText), MaxLength(8000)]
		public string WebHookRequestBody { get; set; }


		[PropMeta(Group = "Generate Task", GroupIcon = "fad fa-tasks", ShowOnCreate = false, ShowOnEdit = true)]
		public string TaskTitle { get; set; }

		[PropMeta(Group = "Generate Task", GroupIcon = "fad fa-tasks", ShowOnCreate = false, ShowOnEdit = true)]
		public string TaskDescription { get; set; }

		[PropMeta(Group = "Generate Task", GroupIcon = "fad fa-tasks", ShowOnCreate = false, ShowOnEdit = true)]
		public Tasks.TaskListItem.TaskPriorities TaskPriority { get; set; }

		[PropMeta(Group = "Generate Task", GroupIcon = "fad fa-tasks", ShowOnCreate = false, ShowOnEdit = true)]
		public bool TaskCompletionNote { get; set; }

		[PropMeta(Group = "Generate Task", GroupIcon = "fad fa-tasks", ShowOnCreate = false, ShowOnEdit = true)]
		public int? TaskDueDays { get; set; }

		[PropMeta(Group = "Function", GroupIcon = "fad fa-cogs", ShowOnCreate = false, ShowOnEdit = true)]
		public string EntityFunction { get; set; }


		public enum WebhookBodyTypes
        {
			[PropMeta(Icon = "fad fa-box")]
			JsonEntity,
			[PropMeta(Icon = "fad fa-asterisk")]
			Custom,
			[PropMeta(Icon = "fad fa-ban")]
			None
        }

		public enum WebhookRequestTypes
		{
			[PropMeta(Icon = "fad fa-hand-receiving")]
			GET,
			[PropMeta(Icon = "fad fa-mailbox")]
			POST,
			[PropMeta(Icon = "fad fa-hand-holding-box")]
			PUT,
			[PropMeta(Icon = "fad fa-trash")]
			DELETE
		}

		public enum WebhookNotificationType
		{
			[PropMeta(Icon = "fad fa-user")]
			User,
			[PropMeta(Icon = "fad fa-users")]
			Group,
			[PropMeta(Icon = "fad fa-sitemap")]
			Organisation,
			[PropMeta(Icon = "fad fa-asterisk")]
			Everyone,
		}

		public enum FunctionTypes
        {
			Entity
        }


		public enum Types
        {
			[PropMeta(Icon = "fad fa-sms")]
			SendSMS,
			[PropMeta(Icon = "fad fa-bell")]
			SendNotification,
			[PropMeta(Icon = "fad fa-at")]
			SendEmail,
			[PropMeta(Icon = "fad fa-browser")]
			WebHook,
			[PropMeta(Icon = "fad fa-tasks")]
			GenerateTask,
			[PropMeta(Icon = "fad fa-cogs")]
			Function,
        }

	}
}

