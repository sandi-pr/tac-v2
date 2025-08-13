using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MoltenCore.Data.SQL.Entities.Dynamic
{
    [TypeMeta(App = "Dynamic Entities", AutoNav = Constants.Enums.AutoNav.None, Name = "Entity Property Definition", Plural = "Entity Property Definitions", DisableDetailsPage = true, Icon = "fad fa-edit")]
    public class DynamicPropertyDefinition : BaseEntity
    {
        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), MaxLength(100)]
        public string DisplayName { get; set; }


        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = false, ShowOnCreate = false, ShowOnEdit = false), ReadOnly, MaxLength(100)]
        public string Name { get; set; }

        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), Icon, MaxLength(60)]
        public string Icon { get; set; }


        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true)]
        public DynamicPropertyTypes Type { get; set; }

        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), DataType(DataType.MultilineText), MaxLength(400)]
        public string HelpText { get; set; }






        [PropMeta(Group = "Validation", GroupIcon = "fad fa-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool IsRequired { get; set; }

        [PropMeta(Group = "Validation", GroupIcon = "fad fa-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool IsReadOnly { get; set; }

        [PropMeta(Group = "Validation", GroupIcon = "fad fa-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), MaxLength(300)]
        public string RegularExpression { get; set; }

        [PropMeta(Group = "Validation", GroupIcon = "fad fa-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true)]
        public int MaxLength { get; set; }



        [PropMeta(Group = "Display", Icon = "fad fa-table", GroupIcon = "fad fa-desktop", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool ShowOnTable { get; set; }

        [PropMeta(Group = "Display", Icon = "fad fa-asterisk", GroupIcon = "fad fa-desktop", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool ShowOnCreate { get; set; } = true;

        [PropMeta(Group = "Display", Icon = "fad fa-pencil", GroupIcon = "fad fa-desktop", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool ShowOnEdit { get; set; } = true;

        [PropMeta(Group = "Display", Icon = "fad fa-info-square", GroupIcon = "fad fa-desktop", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool ShowOnInfo { get; set; } = true;

        [PropMeta(Group = "Display", Icon = "fad fa-sort", GroupIcon = "fad fa-desktop", ShowOnTable = false, ShowOnCreate = false, ShowOnEdit = false)]
        public int DisplayOrder { get; set; }


        [PropMeta()]
        public virtual DynamicSectionDefinition Parent { get; set; }

        public void OnPropertyChanged(PropertyInfo prop, object session)
        {
            if(prop.Name == nameof(Type))
            {
                var fake = new DynamicEntityProperty() { Property = this };
                Icon = fake.GetProperty().Meta().Icon;
            }
        }
    }

    public enum DynamicPropertyTypes
    {
        [PropMeta(Icon = "fad fa-pencil")]
        Text,
        [PropMeta(Icon = "fad fa-edit")]
        MultlineText,
        [PropMeta(Icon = "fad fa-calculator")]
        Number,
        [PropMeta(Icon = "fad fa-toggle-on")]
        Boolean,
        [PropMeta(Icon = "fad fa-calculator")]
        Decimal,
        [PropMeta(Icon = "fad fa-calculator")]
        LongNumber,
        [PropMeta(Icon = "fad fa-clock")]
        DateTime,
        [PropMeta(Icon = "fad fa-stopwatch")]
        TimeSpan,
        [PropMeta(Icon = "fad fa-at")]
        EmailAddress,
        [PropMeta(Icon = "fad fa-ticket")]
        Tags,
        [PropMeta(Icon = "fad fa-map")]
        MapLocation,
        [PropMeta(Icon = "fad fa-calendar")]
        Date,
        [PropMeta(Icon = "fad fa-alarm-clock")]
        Time,
        [PropMeta(Icon = "fad fa-money-bill")]
        Currency,
        [PropMeta(Icon = "fad fa-percent")]
        Percentage,
        [PropMeta(Icon = "fad fa-phone")]
        PhoneNumber,
        [PropMeta(Icon = "fad fa-browser")]
        WebsiteAddress,
        [PropMeta(Icon = "fad fa-book")]
        Dictionary
    }
}
