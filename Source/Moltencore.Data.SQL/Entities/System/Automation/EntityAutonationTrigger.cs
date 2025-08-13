using MoltenCore.Attributes;
using System;
namespace MoltenCore.Data.SQL.Entities.System
{
	[TypeMeta(AutoNav = Constants.Enums.AutoNav.None)]
	public class EntityAutomationTrigger : BaseEntity
	{
		public EntityAutomationTrigger() { }

		public virtual EntityAutomation Automation { get; set; }

		[PropMeta(ShowOnCreate = true, ShowOnEdit = false)]
		public Types Type { get; set; }

		public enum Types
        {
			[PropMeta(Icon = "fad fa-asterisk")]
			EntityCreated,
			[PropMeta(Icon = "fad fa-trash")]
			EntityDeleted,
			[PropMeta(Icon = "fad fa-edit")]
			EntityUpdated,
			[PropMeta(Icon = "fad fa-clipboard-check")]
			EntityProcessStageChanged,
			[PropMeta(Icon = "fad fa-image-polaroid")]
			PhotoAdded,
			[PropMeta(Icon = "fad fa-comments")]
			CommentAdded,
			[PropMeta(Icon = "fad fa-child")]
			ChildAdded,
			[PropMeta(Icon = "fad fa-trash")]
			ChildDeleted,
			[PropMeta(Icon = "fad fa-edit")]
			ChildUpdated,
			[PropMeta(Icon = "fad fa-bell-slash")]
			Unsubscribed,
			[PropMeta(Icon = "fad fa-bell")]
			Subscribed,
			[PropMeta(Icon = "fad fa-qrcode")]
			QRCodeAdded,
			[PropMeta(Icon = "fad fa-thumbs-down")]
			Unliked,
			[PropMeta(Icon = "fad fa-thumbs-up")]
			Liked,
			[PropMeta(Icon = "fad fa-sticky-note")]
			NoteAdded,



			/*			[PropMeta(Icon = "fad fa-play")]
						ActionPerformed,
						[PropMeta(Icon = "fad fa-pencil")]
						PropertyValueChanged,
						[PropMeta(Icon = "fad fa-file")]
						FileAdded,
						[PropMeta(Icon = "fad fa-eye")]
						EntityViewed,*/
		}

	}
}

