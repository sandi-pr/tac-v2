using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Web.UI.Components.Core.ListingView;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class ListingViewModalStackItem : ModalStackItem
    {
        public ListingViewModalStackItem(ListingViewComponent2 listing, Mode mode, FilterItem filter = null) : base(null)
        {
            Listing = listing;
            Filter = filter;
            switch (mode)
            {
                case Mode.Fields:
                    Title = "Fields / Columns";
                    ShowConfirmButton = false;
                    CancelText = "Done";
                    Icon = WebIcon.Duotone.Columns;
                    break;
                case Mode.Filters:
                    Title = "Filters";
                    ShowConfirmButton = true;
                    Size = SizeType.Medium;
                    Icon = WebIcon.Duotone.Filter;
                    CancelText = "Cancel";
                    ConfirmText = "Filter";
                    break;
                case Mode.Export:
                    Title = "Export";
                    Icon = WebIcon.Duotone.Download;
                    break;
                case Mode.Import:
                    Title = "Import Wizard";
                    ShowConfirmButton = false;
                    Icon = WebIcon.Duotone.Upload;
                    CancelText = "Done";
                    ShowCancelButton = false;
                    break;
                case Mode.QucikFilters:
                    Title = "Quick Filters";
                    ShowConfirmButton = false;
                    Icon = WebIcon.Duotone.Books;
                    CancelText = "Cancel";
                    ShowCancelButton = true;
                    Size = SizeType.Default;
                    break;
            }
            CurrentMode = mode;
        }

        public enum Mode
        {
            Fields,
            Filters,
            Export,
            Import,
            QucikFilters
        }
        public FilterItem Filter { get; set; }
        public Mode CurrentMode { get; set; }
        public ListingViewComponent2 Listing { get; set; }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            Filtercheck();
            return response;
        }
        void Filtercheck()
        {
            if (CurrentMode == Mode.Filters && Filter != null)
            {
                if (Filter.IsSpecificUser && Filter.UserFilter == null) { Filter.ClearSelections(); }
                if (Filter.Type == FilterType.Assignee && Filter.UserFilter == null) { Filter.ClearSelections(); }
                if (Filter.IsSpecificUserDepartment && Filter.UserFilter == null) { Filter.ClearSelections(); }
                if (Filter.IsSpecificUserGroup && Filter.UserFilter == null) { Filter.ClearSelections(); }
                if (Filter.IsSpecificUserManager && Filter.UserFilter == null) { Filter.ClearSelections(); }
                if (Filter.IsSpecificUserOrganisation && Filter.UserFilter == null) { Filter.ClearSelections(); }
                if (Filter.IsSpecificDate && Filter.Date == null) { Filter.ClearSelections(); }
                if (Filter.IsDuringDate && Filter.After == null) { Filter.ClearSelections(); }
                if (Filter.IsDuringDate && Filter.Before == null) { Filter.ClearSelections(); }
                if (Filter.IsAfterDate && Filter.After == null) { Filter.ClearSelections(); }
                if (Filter.IsBeforeDate && Filter.Before == null) { Filter.ClearSelections(); }
            }
        }
        public override async Task<ModalConfirmResult> Confirmed()
        {
            Filtercheck();
            switch (CurrentMode)
            {
                case Mode.Fields:
                    Listing.UpdateUI();
                    return new ModalConfirmResult() { Result = true, Success = true };
                case Mode.Filters:
                    Listing.UpdateUI();
                    return new ModalConfirmResult() { Result = true, Success = true };
                case Mode.Export:
                    await Listing.DoExport();
                    return new ModalConfirmResult() { Result = true, Success = true };
                case Mode.Import:
                    return new ModalConfirmResult() { Result = true, Success = true };
                case Mode.QucikFilters:
                    return new ModalConfirmResult() { Result = true, Success = true };
            }
            return new ModalConfirmResult() { Result = true, Success = true };
        }
    }
}
