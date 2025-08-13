using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.TestPortal.Data
{
    [TypeMeta(App = "Example", ModalFormSize = SizeType.Default, Notes = true, AppIcon = "fad fa-address-book", QRCode = true, AutoNav = AutoNav.Home, Icon = "fad fa-id-card", Description = @"An example class for the wiki.", CanBeImported = true, CanBeExported = true,  Photos = true, Comments = true, AuditTrail = true, Attachments = true, GranularPermissions = true, GlobalSearch = true, Tasks = true, Comms = true)]
    public class TestChild : BaseEntity
    {


        [PropMeta(Group = "Details", Icon = "fad fa-upload", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true, Help = "Some HELP")]
        public string Name { get; set; }

        [PropMeta(Group = "Details", Icon = "fad fa-upload", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true, Help = "Some HELP")]
        public Weight TimeDuration { get; set; }

        [PropMeta(Group = "Details", Icon = "fad fa-upload", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true, Help = "Some HELP")]
        public virtual TestEntity LevelAbove { get; set; }

        public override string ToString()
        {
            return Name;
        }
        public enum Statuses
        {
            [PropMeta(Icon = "fad fa-asterisk")]
            Draft,
            [PropMeta(Icon = "fad fa-thumbs-up")]
            Approved,
            [PropMeta(Icon = "fad fa-ban")]
            Rejected,
            [PropMeta(Icon = "fad fa-paper-plane")]
            Sent,
            [PropMeta(Icon = "fad fa-credit-card")]
            Paid,
            [PropMeta(Icon = "fad fa-clipboard-check")]
            Completed,
            [PropMeta(Icon = "fad fa-times")]
            Cancelled
        }
    }

}
