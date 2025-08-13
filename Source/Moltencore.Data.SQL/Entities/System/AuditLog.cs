using MoltenCore.Attributes;
using MoltenCore.Constants;
using System;
using MoltenCore.Constants.Enums;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
        App = "System", 
        AutoNav = AutoNav.None,
        Name = "Audit Log", 
        Description ="Used to track the changes of objects as they are saved to the database.", 
        Plural = "Audit Logs", 
        AuditTrail =false,
        Icon = "fad fa-clipboard-check")
    ]
    public class AuditLog : BaseEntity
    {
        public AuditLog() : base() 
        {

        }

        [PropMeta(ShowOnTable = true), MaxLength(400)]
        public string ModelType { get; set; }


        [PropMeta(ShowOnTable = true)]
        public AuditLogTypes Type { get; set; }
        [PropMeta(ShowOnTable = true),MaxLength(400)]
        public string NewValue { get; set; }
        [PropMeta(ShowOnTable = true), MaxLength(400)]
        public string OldValue { get; set; }
        [PropMeta(ShowOnTable = true), MaxLength(400)]
        public string Property { get; set; }
        [PropMeta(ShowOnTable = true)]
        public Guid ModelId { get; set; }

        public string UIIcon()
        {
            switch (Type)
            {
                case AuditLogTypes.Created:
                    return "fad fa-asterisk";
                case AuditLogTypes.Deleted:
                    return "fad fa-trash";
                case AuditLogTypes.ObjectEdit:
                    return "fad fa-save";
                case AuditLogTypes.PropertyEdit:
                    return "fad fa-money-check-edit";
                case AuditLogTypes.Reverted:
                    return "fad fa-undo";
                case AuditLogTypes.Login:
                    return "fad fa-sign-in";
                case AuditLogTypes.Logout:
                    return "fad fa-sign-out";
                case AuditLogTypes.Register:
                    return "fad fa-user-check";
                case AuditLogTypes.ViewDetails:
                    return "fad fa-eye";
                case AuditLogTypes.ViewDashboard:
                    return "fad fa-chart-line";
                case AuditLogTypes.ViewListing:
                    return "fad fa-clipboard-list";
                case AuditLogTypes.FailedLogin:
                    return "fad fa-exclamation-circle";
            }
            return "fad fa-circle";
        }
        public string UIColor()
        {
            switch (Type)
            {
                case AuditLogTypes.Created:
                    return "success";
                case AuditLogTypes.Deleted:
                    return "danger";
                case AuditLogTypes.ObjectEdit:
                    return "success";
                case AuditLogTypes.PropertyEdit:
                    return "warning";
                case AuditLogTypes.Reverted:
                    return "danger";
                case AuditLogTypes.Login:
                    break;
                case AuditLogTypes.Logout:
                    break;
                case AuditLogTypes.Register:
                    break;
                case AuditLogTypes.ViewDetails:
                    return "info";
                case AuditLogTypes.ViewDashboard:
                    break;
                case AuditLogTypes.ViewListing:
                    return "info";
                case AuditLogTypes.FailedLogin:
                    break;
            }
            return "dark";
        }
        public string UIText(bool showName = false, bool forType = false)
        {
            var ret = "...";
            var connector = "the";
            if (forType) { connector = "a"; }
            var name = BaseDB.DataTypes.FirstOrDefault(f => f.Name == ModelType)?.Meta().Name;
            var user = "System Account ";
            if(Creator != null)
            {
                user = Creator.DisplayName + " ";
            }
            if (showName == false) { user = ""; }
            switch (Type)
            {
                case AuditLogTypes.Created:
                    return user + "Created " + connector + " " + name;
                case AuditLogTypes.Deleted:
                    return user + "Deleted " + connector + "  " + name;
                case AuditLogTypes.ObjectEdit:
                    return user + "Saved changes to " + connector + "  " + name;
                case AuditLogTypes.PropertyEdit:
                    return user + "Changed the value of '" + Property +"' from " + OldValue + " to " + NewValue;
                case AuditLogTypes.Reverted:
                    break;
                case AuditLogTypes.Login:
                    break;
                case AuditLogTypes.Logout:
                    break;
                case AuditLogTypes.Register:
                    break;
                case AuditLogTypes.ViewDetails:
                    return user + "Viewed the details of " + connector + "  " + name;
                case AuditLogTypes.ViewDashboard:
                    break;
                case AuditLogTypes.ViewListing:
                    break;
                case AuditLogTypes.FailedLogin:
                    break;
            }
            return ret;
        }
    }
}
