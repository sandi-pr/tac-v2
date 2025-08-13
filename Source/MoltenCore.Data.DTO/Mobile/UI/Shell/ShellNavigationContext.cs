using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile.UI.Shell
{
    public class ShellNavigationContext
    {
        public List<ShellFlyoutItemContext> FlyoutItems { get; set; } = new List<ShellFlyoutItemContext>();
    }

    public class ShellItemContext
    {
        public bool IsVisible { get; set; } = true;
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Route { get; set; }
        public DisplayOptions DisplayOptions { get; set; }

        public string ShellBackgroundColor { get; set; }
        public string TabBarBackgroundColor { get; set; }
        public bool TabBarVisible { get; set; } = true;
        public bool NavBarVisible { get; set; } = true;
        public bool NavBarShadow { get; set; } = true;

    }

    public class ShellFlyoutItemContext : ShellItemContext
    {
        public List<ShellTabContext> Tabs { get; set; } = new List<ShellTabContext>();
        public bool IsMenuItem { get; set; }
        public string Command { get; set; }
        public string CommandParameter { get; set; }
    }

    public class ShellTabContext : ShellItemContext
    {
        public List<ShellContentContext> Content { get; set; } = new List<ShellContentContext>();
    }

    public class ShellContentContext : ShellItemContext
    {
        public ContentType Type { get; set; }
        public List<PageParameter> Parameters { get; set; } = new List<PageParameter>();
        public class PageParameter
        {
            public string Type { get; set; }
            public string Value { get; set; }

        }
    }

 

    public enum ContentType
    {
        Listing,
        Dashboard,
        Create,
        Edit,
        Map,
        GenericPage,
        TypeAdminSettings,
        Info,
        Audit,
        Comments,
        Attachments,
        Notifications,
        Messaging,
        Tasks,
        UserDirectory,
        Home,
    }

    public enum DisplayOptions
    {
        AsSingleItem = 0,
        AsMultipleItems = 1
    }
}

