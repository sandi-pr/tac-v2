using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile.UI
{
    public class InfoPanelContext
    {
        public string Title { get; set; }
        public List<InfoItemGroup> Groups { get; set; } = new List<InfoItemGroup>();
    }

    public class InfoItemGroup
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string TextColor { get; set; }
        public List<InfoItem> Groups { get; set; } = new List<InfoItem>();
    }

    public class InfoItem
    {
        public string Title { get; set; }
        public string Value { get; set; }
        public string Icon { get; set; }
        public string Textcolor { get; set; }
    }

    public class DetailsContext
    {
        public List<DetailsContextTab> Tabs { get; set; } = new List<DetailsContextTab>();
        public List<EntityAction> Actions { get; set; } = new List<EntityAction>();
        public string PageTitle { get; set; } = "Details";
        public string ModelTitle { get; set; }
    }

    public class EntityAction
    {
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Type { get; set; }
        public string Id { get; set; }
    }

    public class DetailsContextTab
    {
        public DetailsContextTab(string name, WebIcon icon, TabTypes tabType, string type = null, string id = null)
        {
            Id = id;
            Name = name;
            Icon = icon.CssClass;
            TabType = tabType;
            Type = type;

        }
        public DetailsContextTab() { }
        public enum TabTypes
        {
            Info,
            Map,
            Edit,
            Audit,
            Photos,
            Listing,
            Files,
            Comments,
            Form
        }

        public string Name { get; set; }
        public TabTypes TabType { get; set; }
        public string Id { get; set; }
        public string Type { get; set; }
        public string Icon { get; set; }
        public string Badge { get; set; }
    }
}
