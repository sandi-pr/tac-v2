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
    [TypeMeta(App = "Example", DefaultListingDisplayMode = ListingViewDisplayMode.Table, SortDescending = true, ModalFormSize = SizeType.Default, Kanban =true, Notes = true, AppIcon = "fad fa-box", QRCode = true, AutoNav = AutoNav.Home, Icon = "fad fa-id-card", Description = @"An example class for the wiki.", CanBeImported = true, CanBeExported = true,  Photos = true, Comments = true, AuditTrail = true, Attachments = true, GranularPermissions = true, GlobalSearch = true, Tasks = true, Comms = true)]
    public class TestEntity : BaseEntity
    {
        [PropMeta(Group = "Process", ModalColSpan = 6, Icon = "fad fa-upload", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public Statuses Status { get; set; }

        [PropMeta(Group = "Text", ModalColSpan = 6, Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true, Help = "Some HELP"), CoreDictionary(TestEntityLogic.TestDictionaryKey)]
        public virtual DictionaryItem TestDic { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public virtual TestEntity Parent { get; set; }
        [PropMeta(ListingCounter = false)]
        public virtual List<TestEntity> Children { get; set; }

        [PropMeta(ListingCounter = true)]
        public virtual List<TestChild> Childs { get; set; }

        public override string ToString()
        {
            return Status.ToString();
        }

        public string Derpinga { get; set; }
        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public virtual Organisation Organisation { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"),AccountingAccount]
        public string StringValue { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.EmailAddress)]
        public string EmailValue { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.PhoneNumber), MaxLength(99)]
        public string PhoneValue { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Url)]
        public string Url { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Password)]
        public string Password { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Html)]
        public string HtmlValue { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.MultilineText)]
        public string MultiLineText { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        [MultiSelect]
        public string MultiSelect { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        [Dropdown]
        public string Dropdown { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), Icon]
        public string Icon { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), Color]
        public string Color { get; set; }

        [PropMeta(Group = "Text", Icon = "fad fa-pencil", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.CreditCard)]
        public string CreditCard { get; set; }

        public class TestListSource : IListSource
        {
            public List<ListItem> Items(object session, object context)
            {
                return new List<ListItem>() {
                    new ListItem("a","a"),
                     new ListItem("b","b"),
                      new ListItem("c","c"),
                };
            }
        }



        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Currency)]
        public decimal Currency { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public decimal Decimal { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public int Integer { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public float Float { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), Percent]
        public decimal Percent { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Currency)]
        public decimal? NullableCurrency { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public decimal? NullableDecimal { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public int? NullableInteger { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public float? NullableFloat { get; set; }

        [PropMeta(Group = "Numbers", Icon = "fad fa-calculator", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), Percent]
        public decimal? NullablePercent { get; set; }




        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Time)]
        public DateTime Time { get; set; }

        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public DateTime Both { get; set; }

        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public TimeSpan Timespan { get; set; }

        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Date)]
        public DateTime? NullableDate { get; set; }

        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP"), DataType(DataType.Time)]
        public DateTime? NullableTime { get; set; }

        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public DateTime? NullableBoth { get; set; }
        [PropMeta(Group = "Temporal", Icon = "fad fa-clock", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public TimeSpan? NullableTimespan { get; set; }


        [PropMeta(Group = "Location, Size, Measurements", Icon = "fad fa-globe", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public GeoLocation GeoLocation { get; set; }

        [PropMeta(Group = "Location, Size, Measurements", Icon = "fad fa-globe", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public GeoLines GeoLine { get; set; }

        [PropMeta(Group = "Location, Size, Measurements", Icon = "fad fa-globe", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public Dimensions Dimensions { get; set; }

        [PropMeta(Group = "Location, Size, Measurements", Icon = "fad fa-globe", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public Weight Weight { get; set; }

        [PropMeta(Group = "Location, Size, Measurements", Icon = "fad fa-globe", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public Length Length { get; set; }



        [PropMeta(Group = "Files & Uploads", Icon = "fad fa-upload", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public UploadedFile File { get; set; }

        [PropMeta(Group = "Files & Uploads", Icon = "fad fa-upload", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public UploadedImage Image { get; set; }

        [PropMeta(Group = "Files & Uploads", Icon = "fad fa-upload", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = false, Help = "Some HELP")]
        public UploadedVideo Video { get; set; }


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
