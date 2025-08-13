using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile.UI
{
    public class ListingViewModelContext
    {
        public string Title { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string SearchTerm { get; set; }
        public string SortField { get; set; }
        public bool Descending { get; set; }
        public List<FilterItem> Filters { get; set; } = new List<FilterItem>();
        public List<FilterItem> QuickFilters { get; set; } = new List<FilterItem>();
        public string SystemDefinedQuickFilter { get; set; }
        public List<SortField> SortFields { get; set; } = new List<SortField>();
        public bool CanAdd { get; set; } = true;
        public bool CanSort { get; set; } = true;
        public bool CanSearch { get; set; } = true;
        public bool CanDownload { get; set; } = true;
        public bool CanScan { get; set; }
        public ListingDisplayMode DisplayMode { get; set; }
        public ListingActionType ActionType { get; set; }
        public bool HasFilters
        {
            get { return (Filters?.Count ?? 0) > 0; }
        }

        public List<EntityAction> Actions { get; set; } = new List<EntityAction>();
    }

    public enum ListingDisplayMode
    {
        List,
        Grid
    }

    public enum ListingActionType
    {
        Details,
        Edit
    }

    public class SortField
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Icon { get; set; }
    }

    public class ListingViewPageRequest
    {
        public string Type { get; set; }
        public int PageSize { get; set; }
        public int Page { get; set; }
        public string Search { get; set; }
        public string Sort { get; set; }
        public bool Descending { get; set; }
        public List<FilterItem> Filters { get; set; }
        public string ParentId { get; set; }
        public string ParentType { get; set; }
    }

    public class ListingItem
    {
        public string Title { get; set; }
        public List<ListingItemValue> Values { get; set; } = new List<ListingItemValue>();
        public string Id { get; set; }
        public string Type { get; set; }
        public bool IsDbType { get; set; }
        public string DetailsContext { get; set; } 
        public string Color { get; set; }
        public string TitleColor { get; set; }
        public string SubTitle { get; set; }
        public string Status { get; set; }

        public bool ShowAvatar { get; set; }
        public string AvatarColor { get; set; }
        public string AvatarUrl { get; set; }
        public string AvatarText { get; set; }

        public bool ShowImage => AvatarUrl != null;
        public bool ShowIcon => AvatarIcon != null && !ShowImage;
        public bool ShowInitials => AvatarText != null && !ShowIcon && !ShowImage;

        public bool SubTitleIsVisible => !String.IsNullOrEmpty(SubTitle);
        public bool StatusIsVisible => !String.IsNullOrEmpty(Status);

        public string AvatarIcon { get; set; }
        public string SubTitleColor { get; set; }

        public class ListingItemValue
        {
            public string Title { get; set; }
            public string Value { get; set; }
            public string Icon { get; set; }
            public string TextColor { get; set; }
            public string IconColor { get; set; }
        }
    }
}
