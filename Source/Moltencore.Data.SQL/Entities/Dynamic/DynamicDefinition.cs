using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic.CompilerServices;
using MoltenCore.Attributes;

namespace MoltenCore.Data.SQL.Entities.Dynamic
{
    [TypeMeta(App = "Dynamic Entities", AutoNav = Constants.Enums.AutoNav.None, Name = "Entity Definition", Plural = "Entity Definitions", Icon = "fad fa-book-spells")]
    public class DynamicDefinition : BaseEntity
    {
        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), MaxLength(200)]
        public string Name { get; set; }

        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = false, ShowOnCreate = false, ShowOnEdit = false,ShowOnInfo = false), MaxLength(200)]
        public string TypeName { get; set; }


        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), MaxLength(200)]
        public string Plural { get; set; }


        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), Icon, MaxLength(20)]
        public string Icon { get; set; }

        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), Color, MaxLength(20)]
        public string Color { get; set; }

        [PropMeta(Group = "General", GroupIcon = "fad fa-info-square", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), DataType(DataType.MultilineText), MaxLength(400)]
        public string Description { get; set; }



        [PropMeta(Group = "UI & Navigation", GroupIcon = "fad fa-directions", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true)]
        public DynamicSidebarNavigation SidebarNavigation { get; set; }

        [PropMeta(Group = "UI & Navigation", GroupIcon = "fad fa-directions", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ListingView { get; set; } = true;

        [PropMeta(Group = "UI & Navigation", GroupIcon = "fad fa-directions", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool DetailsView { get; set; } = true;

        [PropMeta(Group = "UI & Navigation", GroupIcon = "fad fa-directions", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool CreateView { get; set; } = true;

        [PropMeta(Group = "UI & Navigation", GroupIcon = "fad fa-directions", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool DashboardView { get; set; }



        [PropMeta(Group = "Details View Features", GroupIcon = "fad fa-newspaper", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool InfoPanel { get; set; } = true;


        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-list-alt"), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool GranularPermissions { get; set; } = true;

        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-list-alt"), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool CanBeCreated { get; set; } = true;

        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-pencil"), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool CanBeEdited { get; set; } = true;

        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-trash"), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool CanBeDeleted { get; set; } = true;

        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-newspaper"), BoolStyle(BoolStyle.Styles.YesNo)]
        public bool CanViewDetails { get; set; } = true;
        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-comments-alt"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Comments { get; set; }
        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-upload"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Attachments { get; set; }
        [PropMeta(Group = "Entity Features", GroupIcon = "fad fa-box-check", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true, Icon = "fad fa-history"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AuditTrail { get; set; } = true;


        public virtual DynamicApp App { get; set; }

        [PropMeta(NavTab =false)]
        public virtual List<DynamicSectionDefinition> Sections { get; set; }
        public virtual List<DynamicEntity> Entities { get; set; }
    }

    public enum DynamicSidebarNavigation
    {
        Disabled,
        HomeGroup,
        ListGroup
    }
}
