using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using MoltenCore.Data;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace MoltenCore.Web.UI
{
    public class UINavigationContext
    {
        UIContext UI { get; set; }
        public UINavigationContext(UIContext ui)
        {
            UI = ui;
            LeftSidebar = new List<LeftNavBarCategory>();
            RightSidebar = new List<RightNavTab>();
            TopBarRight = new List<TopNav>();
            TopBarLeft = new List<TopNav>();
            UserMenu = new TopNav() { 
                Name = "User"
            };
            AdminMenu = new TopNav() { 
                Name = "Admin"
            };
            ReportMenu = new TopNav() { 
                Name = "Reports" 
            };
        }
        public string Path { get; set; }

        public List<LeftNavBarCategory> LeftSidebar { get; set; }
        public List<RightNavTab> RightSidebar { get; set; }

        public List<TopNav> TopBarRight { get; set; }
        public List<TopNav> TopBarLeft { get; set; }
        public TopNav UserMenu { get; set; }
        public TopNav AdminMenu { get; set; }
        public TopNav ReportMenu { get; set; }

        public TopNav TopRight(string name, WebIcon icon, bool hasnew, string roles, TopMenuStyle style)
        {
            var ret = new TopNav()
            {
                Name = name,
                Icon = icon,
                HasNew = hasnew,
                Roles = roles,
                Style = style
            };
            TopBarRight.Add(ret);

            return ret;
        }

        public TopNav TopLeft(string name, WebIcon icon, bool hasnew, string roles, TopMenuStyle style)
        {
            var ret = new TopNav()
            {
                Name = name,
                Icon = icon,
                HasNew = hasnew,
                Roles = roles,
                Style = style
            };
            TopBarLeft.Add(ret);
            return ret;
        }

        public RightNavTab RightNav(string name, WebIcon icon, RightNavTabStyle style)
        {
            var ret = new RightNavTab()
            {
                Name = name,
                Icon = icon,
                Style = style
            };
            RightSidebar.Add(ret);
            return ret;
        }

        public LeftNavBarCategory LeftNav(string name, WebIcon icon, string roles)
        {
            var ret = new LeftNavBarCategory()
            {
                Name = name,
                Icon = icon,
                Roles = roles
            };
            LeftSidebar.Add(ret);
            return ret;
        }
    }

    public class TopNav
    {
        public TopNav() { Footer = new TopMenuFooterBar(); Items = new List<TopMenuItem>(); }
        public string Name { get; set; }
        public WebIcon Icon { get; set; }
        public bool HasNew { get; set; }
        public TopMenuStyle Style { get; set; }
        public TopMenuFooterBar Footer { get; set; }
        public List<TopMenuItem> Items { get; set; }
        public string Roles { get; set; }

        public TopMenuItem AddItem(string name, WebIcon icon, string roles, string href, string badge = null, BadgeType badgecolor = BadgeType.info, string click = null, string subtitle = null)
        {
            var ret = new TopMenuItem()
            {
                Title = name,
                Icon = icon,
                Roles = roles,
                Href = href,
                Badge = badge,
                Subtitle = subtitle,
                BadgeColor = badgecolor,
                Click = click
            };
            Items.Add(ret);
            return ret;
        }

        public TopMenuItem AddItem(string name, string subtitle, string image, string topright, bool isNew, string roles, string href, string click = null)
        {
            var ret = new TopMenuItem()
            {
                Title = name,
                Roles = roles,
                Image = image,
                New = isNew,
                Href = href,
                Click = click,
                Subtitle = subtitle,
                TopRight = topright
            };
            Items.Add(ret);
            return ret;
        }

        public TopMenuItem AddItem(string name, string subtitle, WebIcon icon, TopMenuIconColor iconColor, string topright, bool isNew, string roles, string href, string click = null)
        {
            var ret = new TopMenuItem()
            {
                Title = name,
                Roles = roles,
                Icon = icon,
                IconColor = iconColor,
                New = isNew,
                Href = href,
                Click = click,
                Subtitle = subtitle,
                TopRight = topright
            };
            Items.Add(ret);
            return ret;
        }

        public TopMenuItem AddDivider()
        {
            var ret = new TopMenuItem()
            {
                IsDividier = true
            };
            Items.Add(ret);
            return ret;
        }
    }

    public class TopMenuFooterBar
    {
        public TopMenuFooterBar() { LeftActions = new List<TopMenuFooterBarAction>(); RightActions = new List<TopMenuFooterBarAction>(); }
        public List<TopMenuFooterBarAction> LeftActions { get; set; }
        public List<TopMenuFooterBarAction> RightActions { get; set; }

        public TopMenuFooterBarAction AddLeft(string name, WebIcon icon, string roles, string href, string click)
        {
            var ret = Add(name, icon, roles, href, click);
            LeftActions.Add(ret);
            return ret;
        }

        public TopMenuFooterBarAction AddRight(string name, WebIcon icon, string roles, string href, string click)
        {
            var ret = Add(name, icon, roles, href, click);
            RightActions.Add(ret);
            return ret;
        }

        private TopMenuFooterBarAction Add(string name, WebIcon icon, string roles, string href, string click)
        {
            return new TopMenuFooterBarAction() { 
                 Click = click,
                 Href = href,
                  Icon = icon,
                Name = name, 
                Roles = roles
            };
        }
    }

    public class TopMenuFooterBarAction
    {
        public string Name { get; set; }
        public string Href { get; set; }
        public WebIcon Icon { get; set; }
        public string Click { get; set; }
        public string Roles { get; set; }
    }

    public enum TopMenuStyle
    {
        Standard,
        Grid,
        Media
    }
    public enum TopMenuIconColor
    {
        info,
        warning,
        danger,
        success
    }
    public class TopMenuItem
    {
        public bool IsDividier { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string TopRight { get; set; }
        public WebIcon Icon { get; set; }
        public string Image { get; set; }
        public string Roles { get; set; }
        public string Badge { get; set; }
        public BadgeType BadgeColor { get; set; }
        public TopMenuIconColor IconColor {get;set;}
        public bool New { get; set; }
        public string Href { get; set; }
        public string Click { get; set; }

        public bool IsActive(string path)
        {
            if (path.ToLower().EndsWith(path?.ToLower() ?? "..."))
            {
                return true;
            }
            return false;
        }
    }

    public enum BadgeType
    {
        info,
        warning,
        success,
        danger
    }

    public class RightNavTab
    {
        public RightNavTab() { Items = new List<RightNavCategory>(); }
        public string Name { get; set; }
        public WebIcon Icon { get; set; }
        public List<RightNavCategory> Items { get; set; }
        public RightNavTabStyle Style { get; set; }

        public RightNavCategory AddCategory(string name, WebIcon icon, string roles)
        {
            var ret = new RightNavCategory()
            {
                Name = name,
                Icon = icon,
                Roles = roles
            };
            Items.Add(ret);
            return ret;
        }
    }

    public class RightNavCategory
    {
        public RightNavCategory() { Items = new List<RightNavItem>(); }
        public string Name { get; set; }
        public string Roles { get; set; }
        public WebIcon Icon { get; set; }
        public List<RightNavItem> Items { get; set; }

        public RightNavItem AddItem(string title, string image, RightNavItemStatus status, string roles, string href, string click = null)
        {
            var ret = new RightNavItem()
            {
                Title = title,
                Click = click,
                Href = href,
                Status = status,
                Image = image,
                Roles = roles
            };
            Items.Add(ret);
            return ret;
        }

        public RightNavItem AddItem(string title, Guid userid, RightNavItemStatus status, string roles, string href, string click = null)
        {
            var ret = new RightNavItem()
            {
                Title = title,
                Click = click,
                Href = href,
                Status = status,
                UserId = userid,
                Roles = roles
            };
            Items.Add(ret);
            return ret;
        }

        public RightNavItem AddItem(string title, string subtitle, WebIcon icon, string roles, string href, string click = null)
        {
            var ret = new RightNavItem()
            {
                Title = title,
                Click = click,
                Href = href,
                Icon = icon,
                Roles = roles,
                Subtitle = subtitle
            };
            Items.Add(ret);
            return ret;
        }
    }

    public class RightNavItem
    {
        public RightNavItem() { Actions = new List<RightNavItemAction>(); }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Roles { get; set; }

        public Guid? UserId { get; set; }
        public WebIcon Icon { get; set; }
        public string Image { get; set; }
        public RightNavItemStatus Status { get; set; }
        public List<RightNavItemAction> Actions { get; set; }
        public string Href { get; set; }
        public string Click { get; set; }

        public RightNavItemAction AddAction(string name, WebIcon icon, string roles, string href, string click = null)
        {
            var ret = new RightNavItemAction()
            {
                Name = name,
                Icon = Icon,
                Click = click,
                Href = href,
                Roles = roles
            };
            Actions.Add(ret);
            return ret;
        }

        public bool IsActive(string path)
        {
            if (path.ToLower().EndsWith(path?.ToLower() ?? "..."))
            {
                return true;
            }
            return false;
        }
    }

    public class RightNavItemAction
    {
        public string Name { get; set; }
        public string Href { get; set; }
        public string Click { get; set; }
        public WebIcon Icon { get; set; }
        public string Roles { get; set; }
    }

    public enum RightNavItemStatus
    {
        none,
        info,
        warning,
        success,
        danger
    }

    public enum RightNavTabStyle
    {
        Basic,
        Media
    }

    public class LeftNavBarCategory
    {
        public LeftNavBarCategory() { Items = new List<LeftNavBarItem>(); }
        public string Name { get; set; }
        public WebIcon Icon { get; set; }
        public List<LeftNavBarItem> Items { get; set; }
        public string Roles { get; set; }

        public LeftNavBarItem AddItem(string name, WebIcon icon, string roles, string href = null, string click = null)
        {
            var ret = new LeftNavBarItem()
            {
                Icon = icon,
                Href = href,
                Text = name,
                Click = click,
                Roles = roles
            };
            Items.Add(ret);
            return ret;
        }
    }

    public class LeftNavBarItem
    {
        public LeftNavBarItem() { Items = new List<LeftNavBarItem>(); }
        public string Text { get; set; }
        public string Href { get; set; }
        public string Roles { get; set; }
        public string Click { get; set; }
        public WebIcon Icon { get; set; }
        public List<LeftNavBarItem> Items { get; set; }
        public LeftNavBarItem Parent { get;  set; }

        public bool IsActive(string path, UIContext context)
        {
            if(Parent == null && Settings.Current().UI.AppMenuStyle == Settings.UISettings.AppMenuStyles.Collapsed)
            {
                if(Items.Any())
                {
                    if (context.Breadcrumb.Where(w => w.Name == Text).Any()) { return true; }
                }
            }
            if (path.ToLower().EndsWith(Href?.ToLower() ?? "..."))
            {
                return true;
            }
            if(Items.Where(w => w.IsActive(path, context)).Any())
            {
                return true;
            }
            if (context.Breadcrumb.Where(w => w.Name == Text).Any()) { return true; }
            return false;
        }

        public LeftNavBarItem AddItem(string name, WebIcon icon,string roles, string href, string click = null)
        {
            var ret = new LeftNavBarItem()
            {
                Icon = icon,
                Href = href,
                Text = name,
                Click = click,
                Roles = roles,
                Parent = this
            };
            Items.Add(ret);
            return ret;
        }
    }
}
