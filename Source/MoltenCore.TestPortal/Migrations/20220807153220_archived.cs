using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoltenCore.TestPortal.Migrations
{
    public partial class archived : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Notification",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "Notification",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Handler",
                table: "Notification",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Meta_Archived",
                table: "UserGroup",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_Meta_Archived",
                table: "UserFeed",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_Meta_Archived",
                table: "TodaysTasks",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_Meta_Archived",
                table: "TestEntity",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_Meta_Archived",
                table: "TestChild",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_Meta_Archived",
                table: "TaskListMember",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_Meta_Archived",
                table: "TaskListItem",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_Meta_Archived",
                table: "TaskList",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_Meta_Archived",
                table: "TaggedUser",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_Meta_Archived",
                table: "RoomMessageState",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_Meta_Archived",
                table: "RoomMessage",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_Meta_Archived",
                table: "RoomMember",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Room_Meta_Archived",
                table: "Room",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Meta_Archived",
                table: "Reminder",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_Meta_Archived",
                table: "Rating",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_Meta_Archived",
                table: "ProcessLog",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Meta_Archived",
                table: "Organisation",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_Meta_Archived",
                table: "NotificationPreference",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Meta_Archived",
                table: "Notification",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Note_Meta_Archived",
                table: "Note",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Meta_Archived",
                table: "MobileDevice",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_Meta_Archived",
                table: "MobileApp",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Like_Meta_Archived",
                table: "Like",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Meta_Archived",
                table: "ImageAttachment",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_Meta_Archived",
                table: "EntityAutomationTrigger",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_Meta_Archived",
                table: "EntityAutomationLog",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_Meta_Archived",
                table: "EntityAutomationCondition",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_Meta_Archived",
                table: "EntityAutomationAction",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_Meta_Archived",
                table: "EntityAutomation",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_Meta_Archived",
                table: "DynamicSectionDefinition",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_Meta_Archived",
                table: "DynamicPropertyDefinition",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_Meta_Archived",
                table: "DynamicEntityProperty",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_Meta_Archived",
                table: "DynamicEntity",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_Meta_Archived",
                table: "DynamicDefinition",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_Meta_Archived",
                table: "DynamicApp",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_Meta_Archived",
                table: "DisplayOrderItem",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Meta_Archived",
                table: "DictionaryMultiItemLinkContainer",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_Meta_Archived",
                table: "DictionaryItemLinkItem",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_Meta_Archived",
                table: "DictionaryItem",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_Meta_Archived",
                table: "Dictionary",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Meta_Archived",
                table: "DataStoreValue",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Meta_Archived",
                table: "DataStoreEntity",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_Meta_Archived",
                table: "CustomDashboard",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Meta_Archived",
                table: "CommunicationLog",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Meta_Archived",
                table: "Comment",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_Meta_Archived",
                table: "Bookmark",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Meta_Archived",
                table: "AuditLog",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Meta_Archived",
                table: "Attachment",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_Meta_Archived",
                table: "ApprovalUserGroup",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_Meta_Archived",
                table: "ApprovalUser",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_Meta_Archived",
                table: "ApprovalGroup",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_Meta_Archived",
                table: "ApprovalCondition",
                column: "Meta_Archived");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Meta_Archived",
                table: "AdditionalReference",
                column: "Meta_Archived");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserGroup_Meta_Archived",
                table: "UserGroup");

            migrationBuilder.DropIndex(
                name: "IX_UserFeed_Meta_Archived",
                table: "UserFeed");

            migrationBuilder.DropIndex(
                name: "IX_TodaysTasks_Meta_Archived",
                table: "TodaysTasks");

            migrationBuilder.DropIndex(
                name: "IX_TestEntity_Meta_Archived",
                table: "TestEntity");

            migrationBuilder.DropIndex(
                name: "IX_TestChild_Meta_Archived",
                table: "TestChild");

            migrationBuilder.DropIndex(
                name: "IX_TaskListMember_Meta_Archived",
                table: "TaskListMember");

            migrationBuilder.DropIndex(
                name: "IX_TaskListItem_Meta_Archived",
                table: "TaskListItem");

            migrationBuilder.DropIndex(
                name: "IX_TaskList_Meta_Archived",
                table: "TaskList");

            migrationBuilder.DropIndex(
                name: "IX_TaggedUser_Meta_Archived",
                table: "TaggedUser");

            migrationBuilder.DropIndex(
                name: "IX_RoomMessageState_Meta_Archived",
                table: "RoomMessageState");

            migrationBuilder.DropIndex(
                name: "IX_RoomMessage_Meta_Archived",
                table: "RoomMessage");

            migrationBuilder.DropIndex(
                name: "IX_RoomMember_Meta_Archived",
                table: "RoomMember");

            migrationBuilder.DropIndex(
                name: "IX_Room_Meta_Archived",
                table: "Room");

            migrationBuilder.DropIndex(
                name: "IX_Reminder_Meta_Archived",
                table: "Reminder");

            migrationBuilder.DropIndex(
                name: "IX_Rating_Meta_Archived",
                table: "Rating");

            migrationBuilder.DropIndex(
                name: "IX_ProcessLog_Meta_Archived",
                table: "ProcessLog");

            migrationBuilder.DropIndex(
                name: "IX_Organisation_Meta_Archived",
                table: "Organisation");

            migrationBuilder.DropIndex(
                name: "IX_NotificationPreference_Meta_Archived",
                table: "NotificationPreference");

            migrationBuilder.DropIndex(
                name: "IX_Notification_Meta_Archived",
                table: "Notification");

            migrationBuilder.DropIndex(
                name: "IX_Note_Meta_Archived",
                table: "Note");

            migrationBuilder.DropIndex(
                name: "IX_MobileDevice_Meta_Archived",
                table: "MobileDevice");

            migrationBuilder.DropIndex(
                name: "IX_MobileApp_Meta_Archived",
                table: "MobileApp");

            migrationBuilder.DropIndex(
                name: "IX_Like_Meta_Archived",
                table: "Like");

            migrationBuilder.DropIndex(
                name: "IX_ImageAttachment_Meta_Archived",
                table: "ImageAttachment");

            migrationBuilder.DropIndex(
                name: "IX_EntityAutomationTrigger_Meta_Archived",
                table: "EntityAutomationTrigger");

            migrationBuilder.DropIndex(
                name: "IX_EntityAutomationLog_Meta_Archived",
                table: "EntityAutomationLog");

            migrationBuilder.DropIndex(
                name: "IX_EntityAutomationCondition_Meta_Archived",
                table: "EntityAutomationCondition");

            migrationBuilder.DropIndex(
                name: "IX_EntityAutomationAction_Meta_Archived",
                table: "EntityAutomationAction");

            migrationBuilder.DropIndex(
                name: "IX_EntityAutomation_Meta_Archived",
                table: "EntityAutomation");

            migrationBuilder.DropIndex(
                name: "IX_DynamicSectionDefinition_Meta_Archived",
                table: "DynamicSectionDefinition");

            migrationBuilder.DropIndex(
                name: "IX_DynamicPropertyDefinition_Meta_Archived",
                table: "DynamicPropertyDefinition");

            migrationBuilder.DropIndex(
                name: "IX_DynamicEntityProperty_Meta_Archived",
                table: "DynamicEntityProperty");

            migrationBuilder.DropIndex(
                name: "IX_DynamicEntity_Meta_Archived",
                table: "DynamicEntity");

            migrationBuilder.DropIndex(
                name: "IX_DynamicDefinition_Meta_Archived",
                table: "DynamicDefinition");

            migrationBuilder.DropIndex(
                name: "IX_DynamicApp_Meta_Archived",
                table: "DynamicApp");

            migrationBuilder.DropIndex(
                name: "IX_DisplayOrderItem_Meta_Archived",
                table: "DisplayOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Meta_Archived",
                table: "DictionaryMultiItemLinkContainer");

            migrationBuilder.DropIndex(
                name: "IX_DictionaryItemLinkItem_Meta_Archived",
                table: "DictionaryItemLinkItem");

            migrationBuilder.DropIndex(
                name: "IX_DictionaryItem_Meta_Archived",
                table: "DictionaryItem");

            migrationBuilder.DropIndex(
                name: "IX_Dictionary_Meta_Archived",
                table: "Dictionary");

            migrationBuilder.DropIndex(
                name: "IX_DataStoreValue_Meta_Archived",
                table: "DataStoreValue");

            migrationBuilder.DropIndex(
                name: "IX_DataStoreEntity_Meta_Archived",
                table: "DataStoreEntity");

            migrationBuilder.DropIndex(
                name: "IX_CustomDashboard_Meta_Archived",
                table: "CustomDashboard");

            migrationBuilder.DropIndex(
                name: "IX_CommunicationLog_Meta_Archived",
                table: "CommunicationLog");

            migrationBuilder.DropIndex(
                name: "IX_Comment_Meta_Archived",
                table: "Comment");

            migrationBuilder.DropIndex(
                name: "IX_Bookmark_Meta_Archived",
                table: "Bookmark");

            migrationBuilder.DropIndex(
                name: "IX_AuditLog_Meta_Archived",
                table: "AuditLog");

            migrationBuilder.DropIndex(
                name: "IX_Attachment_Meta_Archived",
                table: "Attachment");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalUserGroup_Meta_Archived",
                table: "ApprovalUserGroup");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalUser_Meta_Archived",
                table: "ApprovalUser");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalGroup_Meta_Archived",
                table: "ApprovalGroup");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalCondition_Meta_Archived",
                table: "ApprovalCondition");

            migrationBuilder.DropIndex(
                name: "IX_AdditionalReference_Meta_Archived",
                table: "AdditionalReference");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Notification",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "Notification",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Handler",
                table: "Notification",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);
        }
    }
}
