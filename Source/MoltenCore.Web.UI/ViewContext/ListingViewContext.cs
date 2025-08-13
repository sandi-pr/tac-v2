using MoltenCore.Constants.Enums;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.DynamicLinq;
using MoltenCore.Data.SQL;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.CustomTypeProviders;
using System.Runtime.CompilerServices;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using MoltenCore.Attributes;
using MoltenCore.Utility;
using System.IO;
using CsvHelper;
using System.Globalization;
using MoltenCore.Web.Security;
using MoltenCore.Constants;
using MoltenCore.Data;
using MoltenCore.Data.SQL.Entities.Dynamic;
using static MoltenCore.Logic.DynamicQueries;
using MoltenCore.Constants.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities.System;
using System.Linq.Expressions;
using System.Diagnostics;

namespace MoltenCore.Web.UI.ViewContext
{
    public class ListingViewContext
    {
        public ListingViewDisplayMode DisplayMode { get; set; }
        public bool Archive { get; set; }
        public IQueryable<object> Data { get; set; }
        public MoltenCore.Logic.ListingReport SystemDefinedQuickFilter { get; set; }
        ISessionService Session { get; set; }
        public ListingViewContext(string fields, string optionalFields, string listFields, IQueryable<object> models, Type dataType, ISessionService session)
        {

            if (dataType != null)
            {
                if (typeof(BaseEntity).IsAssignableFrom(dataType))
                {
                    QuickFilters = dataType.GetBaseEntityLogic().ListingReports(session, models.Cast<BaseEntity>());

                }
            }
            if (listFields == null || listFields == "") { listFields = fields; }
            if (optionalFields == null) { optionalFields = ""; }
            var allFields = fields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            allFields.AddRange(optionalFields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList());
            allFields.AddRange(listFields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList());
            allFields = allFields.Distinct().ToList();

            Session = session;
            DataType = dataType;
            Data = models;
            Fields = String.Join(",", allFields);
            ShowActions = true;
            EnabledColumns = fields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            ListColumns = listFields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();

            if (dataType?.Meta().AutoSortBy != null)
            {
                var sort = dataType.Meta().AutoSortBy;
                if (dataType.GetProperties().Select(s => s.Name).Contains(sort))
                {
                    SortingField = sort;
                    Descending = dataType.Meta().SortDescending;
                }
            }
        }


        public List<FilterItem> _Filters;
        public List<FilterItem> Filters
        {
            get
            {
                if (_Filters != null) { return _Filters; }
                _Filters = DynamicQueries.Filters(DataType, Session).Where(w => DataType.GetProperty(w.PropertyName).Meta().AllowFiltering && !DataType.GetProperty(w.PropertyName).Meta().Private).ToList();
                return _Filters;
            }
        }

        public List<FilterItem> ActiveFilters
        {
            get
            {
                return Filters.Where(w => w.Enabled).ToList();
            }
        }

        public string Q = null;
        public IQueryable<object> Models
        {
            get
            {
                try
                {
                    var ret = Data;
                    if (DataType != null && typeof(BaseEntity).IsAssignableFrom(DataType) && Archive)
                    {
                        ret = ret.IgnoreQueryFilters().Cast<BaseEntity>().Where(w => w.Tenant.Id == Session.Data.TenantId && w.Meta.Archived == true).CastReflected(DataType);
                    }
                    if (SystemDefinedQuickFilter != null)
                    {
                        ret = SystemDefinedQuickFilter.Report(Session);
                    }
                    if (DataType == typeof(DynamicEntity))
                    {

                    }
                    else
                    {
                        foreach (var field in EnabledColumns)
                        {
                            if (typeof(BaseEntity).IsAssignableFrom(DataType.GetProperty(field).PropertyType) && DataType.GetProperty(field).GetCustomAttribute(typeof(System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute)) == null)
                            {
                                ret = ret.Include(field);
                            }
                        }
                        if (Filters.Where(w => w.Enabled).Any())
                        {
                            ret = DynamicQueries.Filter(Session, ret, Filters, DataType);
                        }
                        if (!String.IsNullOrEmpty(SearchTerm))
                        {
                            ret = DynamicQueries.Search(SearchTerm, ret, null, DataType);
                        }
                        if (!String.IsNullOrEmpty(SortingField))
                        {
                            ret = DynamicQueries.SortResults(ret, SortingField, Descending, DataType);
                        }
                    }
                    
                    return ret;
                }
                catch (Exception e)
                {
                    var s = "";
                }
                return null;
            }
        }


        public string Fields { get; set; }
        public int Pagesize = 15;
        public int Page = 0;
        public string SortingField { get; set; }
        public bool Descending { get; set; }
        public bool PagingEnabled = true;

        public List<string> EnabledColumns = new List<string>();
        public List<string> ListColumns = new List<string>();

        public List<object> Selected = new List<object>();
        public void ParseQuerystring(string query)
        {
            var queryString = QueryHelpers.ParseQuery(query);
            var items = new List<KeyValuePair<string, string>>();
            foreach (var key in queryString.Keys)
            {
                items.Add(new KeyValuePair<string, string>(key, queryString[key].First()));
            }

            foreach (var val in items)
            {
                if (val.Key == "mode")
                {
                    DisplayMode = (ListingViewDisplayMode)Enum.Parse(typeof(ListingViewDisplayMode), val.Value);
                }
                if (val.Key == "page")
                {
                    int.TryParse(val.Value, out Page);
                }
                if (val.Key == "search")
                {
                    SearchTerm = val.Value;
                }
                if (val.Key == "pagesize")
                {
                    int.TryParse(val.Value, out Pagesize);
                }
                if (val.Key.StartsWith("f_"))
                {
                    var filterProp = val.Key.Split(new string[] { "f_" }, StringSplitOptions.RemoveEmptyEntries).First();
                    var filter = Filters.Where(w => w.PropertyName == filterProp).FirstOrDefault();
                    if (filter != null)
                    {
                        var ops = val.Value.Split(',').ToList();
                        foreach (var op in ops)
                        {
                            var opKey = op.Split(new string[] { "---" }, StringSplitOptions.RemoveEmptyEntries).First();
                            var opVal = op.Split(new string[] { "---" }, StringSplitOptions.RemoveEmptyEntries).Last();

                            var foundOp = filter.Options.FirstOrDefault(w => w.Key == opKey && w.Value.ToString() == opVal);
                            if (foundOp != null)
                            {
                                filter.CurrentSelections.Add(foundOp);
                            }
                        }
                    }
                }
            }
        }


        public string GenerateQueryString()
        {
            var items = new List<string>();
            foreach (var filter in Filters.Where(w => w.Enabled))
            {
                var r = "f_" + filter.PropertyName + "=" + String.Join(",", filter.CurrentSelections.Select(s => s.Key.ToString() + "---" + s.Value.ToString()));
                items.Add(r);
            }
            items.Add("mode=" + DisplayMode.ToString());
            items.Add("page=" + Page);
            if (SearchTerm != null && SearchTerm != "")
            {
                items.Add("search=" + SearchTerm);
            }
            items.Add("pagesize=" + Pagesize);
            var first = items.First();
            var ret = "?" + first;
            foreach (var item in items.Skip(1))
            {
                ret += "&" + item;
            }
            return ret;
        }

        public void SelectItem(object model)
        {
            if (!Selected.Contains(model))
            {
                Selected.Add(model);
            }
        }
        public void DeselectItem(object model)
        {
            if (Selected.Contains(model))
            {
                Selected.Remove(model);
            }
        }

        public bool ShowActions { get; set; }

        private string _searchTerm;
        public string SearchTerm
        {
            get { return _searchTerm; }
            set { _searchTerm = value; }
        }

        public void ToggleTableField(string field)
        {
            if (EnabledColumns.Contains(field))
            {
                EnabledColumns.Remove(field);
            }
            else
            {
                EnabledColumns.Add(field);
            }
        }

        public void Sort(string field)
        {
            if (field == SortingField)
            {
                Descending = !Descending;
            }
            SortingField = field;
        }

        public class ActionsItem
        {
            public string Name { get; set; }
            public WebIcon Icon { get; set; }
            public string Url { get; set; }
            public TableActionsType Type { get; set; }
            public string Description { get; set; }

            public enum TableActionsType
            {
                Hyperlink,
                QuickEdit,
                QuickView,
                Delete
            }
        }

        public List<ActionsItem> GetActions(object model, ISessionService session)
        {
            var ret = new List<ActionsItem>();
            if (model is BaseEntity)
            {
                var slogic = (model as BaseEntity).GetBaseEntityLogic();
                if (!model.GetType().Meta().DisableDetailsPage)
                {
                    if (slogic.CanViewDetails(session, model as BaseEntity))
                    {
                        var url = (model as BaseEntity).Logic(session).Url;
                        if (url != null)
                        {
                            ret.Add(new ActionsItem() { Icon = WebIcon.Duotone.play, Name = "View", Url = url, Description = "View this items 'Details' page." });
                        }
                    }
                }
                if (model.GetType().Meta().CanBeEdited && model.GetType().HasEditPermissions(session))
                {
                    ret.Add(new ActionsItem() { Icon = WebIcon.Duotone.pencil, Name = "Edit", Type = ActionsItem.TableActionsType.QuickEdit, Description = "Quickly edit key fields from your current location." });
                    if (!model.GetType().Meta().DisableDetailsPage && (model is BaseEntity))
                    {
                        ret.Add(new ActionsItem() { Icon = WebIcon.Duotone.Browser, Name = "Preview", Type = ActionsItem.TableActionsType.QuickView, Description = "View this items 'Details' page from your current location." });
                    }
                }

                if (model.GetType().HasDeletePermissions(session) || model.GetType().HasDeleteMinePermissions(session))
                {
                    if (slogic.CanBeDeleted(session, model as BaseEntity))
                    {
                        if (!model.GetType().HasDeletePermissions(session) && ((BaseEntity)model).Creator.Id != session.CurrentUser.Id)
                        {

                        }
                        else
                        {
                            ret.Add(new ActionsItem() { Icon = WebIcon.Duotone.Trash, Name = "Delete", Type = ActionsItem.TableActionsType.Delete, Description = "Delete this item and any child items linked to it." });
                        }
                    }
                }
            }
            else
            {
                if (model.GetType().GetProperty("Url") != null)
                {
                    var url = model.GetType().GetProperty("Url").GetGetMethod().Invoke(model, null) as string;
                    if (url != null)
                    {
                        ret.Add(new ActionsItem() { Icon = WebIcon.Duotone.play, Name = "View", Url = url, Description = "View this items 'Details' page." });
                    }
                }
            }


            return ret;
        }
        public List<string> FieldList
        {
            get
            {
                var ret = Fields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                foreach (var field in ret.Where(w => w != "").ToList())
                {
                    var hasViewPermission = true;
                    if (DataType != null && DataType.IsSubclassOf(typeof(BaseEntity)))
                    {
                        if (DataType.Meta().GranularPermissions)
                        {
                            var prop = DataType.GetProperty(field);
                            hasViewPermission = prop.HasViewPermissions(Session);
                        }
                        else
                        {
                            hasViewPermission = DataType.HasViewPermissions(Session);
                        }

                    }
                    if (!hasViewPermission) { ret.Remove(field); }
                }
                return ret;
            }
        }

        Type _datatype;
        public Type DataType
        {
            get
            {
                if (Data != null && Data.Any())
                {
                    _datatype = Data.First().GetType();
                }
                if (_datatype == null)
                {
                    if (Data != null && Data.Any())
                    {
                        _datatype = Data.First().GetType();
                    }
                }
                return _datatype;
            }
            set
            {
                _datatype = value;
            }
        }

        List<PropertyInfo> _properties;
        public List<PropertyInfo> Properties
        {
            get
            {
                if (_properties != null) { return _properties; }

                var fieldNames = Fields.Split(',').ToList();
                var type = DataType;
                if (type == null)
                {
                    if (Data.Any())
                    {
                        type = Data.FirstOrDefault().GetType();
                        DataType = type;
                    }
                }
                if (type == null) { return new List<PropertyInfo>(); }
                _properties = type.GetProperties().Where(w => fieldNames.Contains(w.Name)).ToList();
                return _properties;
            }
        }

        public object GetFieldValue(string field, object model)
        {
            try
            {
                PropertyInfo prop = null;
                var target = model;
                if (DataType == typeof(DynamicEntity))
                {
                    (model as DynamicEntity).DynamicLogic(Session).InitializeProperties();
                    var def = (model as DynamicEntity).Properties.FirstOrDefault(s => s.Property.Id.ToString() == field);
                    prop = def.GetProperty();
                    target = def;
                }
                else { prop = target.GetType().GetProperty(field); }

                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                {
                    if (prop.GetCustomAttribute(typeof(System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute)) == null)
                    {
                        if (typeof(BaseEntity).IsAssignableFrom(DataType))
                        {
                            if (!Session.Data.Entry(target).Navigation(field).IsLoaded)
                            {
                                Session.Data.Entry(target).Navigation(field).Load();
                            }
                        }
                    }
                }
                var val = prop.GetValue(target);
                if (prop.IsDictionary())
                {
                    var vall = val as DictionaryItem;
                    if (vall != null)
                    {
                        return "<i style='width:15px;' class='" + vall.Icon + "'></i> " + vall.Name;
                    }
                    return "...";
                }
                if (prop.IsMultiSelect())
                {
                    var vall = val as string;
                    if (vall != null)
                    {
                        List<ListItem> items = new List<ListItem>();
                        if (CachedLists.ContainsKey(prop.Name))
                        {
                            items = CachedLists[prop.Name];
                        }
                        else
                        {
                            CachedLists[prop.Name] = (target as BaseEntity).GetBaseEntityLogic().GetDropdownDataSource(Session, target as BaseEntity, prop.Name);
                        }

                        if (items.Any())
                        {
                            return String.Join(" ", items.Where(w => vall.ToString().Contains(w.Value?.ToString())).Select(s => "<span class='badge badge-sm badge-primary'>" + s.Title + "</span>"));
                        }
                    }
                    return "...";
                }
                if (prop.PropertyType == typeof(TimeSpan) || prop.PropertyType == typeof(TimeSpan?))
                {
                    if (val != null)
                    {
                        return ((TimeSpan)val).ToReadableTimespan();
                    }
                }
                var meta = prop.Meta();
                if (prop.IsDate() && val != null)
                {
                    Trace.WriteLine($"[DEBUG] Field: {field}, Original Value: {val}, Type: {val.GetType()}");

                    val = (DateTime)val;

                    Trace.WriteLine($"[DEBUG] Field: {field}, New Value: {val}, Type: {val.GetType()}");
                }
                if (prop.IsDropDown() && model is BaseEntity)
                {
                    var items = (model as BaseEntity).GetBaseEntityLogic().GetDropdownDataSource(Session, model as BaseEntity, field);
                    var item = items.FirstOrDefault(f => f.Value.Equals(val));
                    if (item != null) { return item.Title; }
                    return "...";
                }
                if (prop.IsTime() && val != null)
                {
                    val = ((DateTime)val).ToString("HH:mm");
                }
                if (val is DBUser) { return val; }
                if (val is BaseEntity) { return val; }
                if (val != null && val.GetType().IsEnum)
                {
                    var name = val.ToString().AddSpaces();
                    return name;
                }
                if (prop.Isbool())
                {
                    var boolStyle = prop.BoolStyle();
                    var name = boolStyle.True;
                    var icon = "fad fa-check-circle";
                    var color = "success";
                    if (((bool)val) == false) { name = boolStyle.False; icon = "fad fa-times-circle"; color = "danger"; }
                    if (DisplayMode == ListingViewDisplayMode.List) { icon = icon.Replace("-circle", ""); }
                    name = "";
                    return "<div style='width:100%;text-align:center;'><i class='text-" + color + " " + icon + "'></i></div>" + name;
                }
                if (prop.IsPercent())
                {
                    if (val is decimal) { val = Math.Round(((decimal)val), 2); }
                    if (val is decimal? && val != null) { val = Math.Round(((decimal?)val).Value, 2); }
                    if (val is double) { val = Math.Round(((double)val), 2); }
                    if (val is double? && val != null) { val = Math.Round(((double?)val).Value, 2); }
                    if (DisplayMode == ListingViewDisplayMode.List) { return val + "%"; }
                    return "<div style='background-color: #343a40b5;' class=\"progress\"><div class=\"progress-bar\" role=\"progressbar\" style=\"width: " + val + "%; height: 16px;\" aria-valuenow=\"" + val + "\" aria-valuemin=\"0\" aria-valuemax=\"100\"><strong style='font-size: 10px;margin-left: 3px;'>" + val + "%</strong></div></div>";
                }

                if (prop.IsIcon()) { val = "<i class='" + val + "'></i>"; }
                if (prop.IsColor()) { val = "<i class='fad fa-square' style='font-size:18px;color:" + (val ?? "#c1c1c1") + ";'></i>"; }
                if (prop.IsCurrency()) { val = Settings.Current().Platform.Currency + val?.ToViewString() ?? "..."; }

                return val?.ToViewString() ?? "...";

            }
            catch (Exception e)
            {
                return "ERROR!?!";
            }
        }
        Dictionary<string, string> _FriendlyFieldName = new Dictionary<string, string>();
        public string FriendlyFieldName(string field)
        {
            if(!_FriendlyFieldName.ContainsKey(field))
            {
                if (DataType == typeof(DynamicEntity))
                {
                    var m = Data.FirstOrDefault() as DynamicEntity;
                    if (m != null)
                    {
                        var dType = m.Type;
                        var props = Session.Data.Set<DynamicPropertyDefinition>().Where(w => w.Parent.Definition.Id == dType.Id).ToList();
                        var dProp = props.SingleOrDefault(s => s.Id.ToString() == field);
                        _FriendlyFieldName[field] = dProp.DisplayName;
                    }
                    else
                    {
                        _FriendlyFieldName[field] = "";
                    }
                }
                else
                {
                    var prop = Properties.FirstOrDefault(s => s.Name == field);
                    if (prop != null)
                    {
                        _FriendlyFieldName[field] = prop.Meta().DisplayName;
                    }
                    else
                    {
                        _FriendlyFieldName[field] = field.AddSpaces();
                    }
                }
            }
            return _FriendlyFieldName[field];
        }

        bool? _AllowCreate = null;
        public bool AllowCreate(object parent)
        {
            _AllowCreate = false;
            if (typeof(BaseEntity).IsAssignableFrom(DataType))
            {
                if (DataType.HasCreatePermissions(Session))
                {
                    var childLogic = DataType.GetBaseEntityLogic();
                    _AllowCreate = childLogic.AllowListingCreate(Session, parent as BaseEntity);
                }
            }
            if (_AllowCreate == null)
            {
            }
            return _AllowCreate.GetValueOrDefault();
        }

        bool? _AllowExport = null;
        public bool AllowExport(object parent)
        {
            _AllowExport = true;
            if (typeof(BaseEntity).IsAssignableFrom(DataType))
            {
                if (DataType.HasViewPermissions(Session))
                {
                    _AllowExport = DataType.Meta().CanBeExported;
                }
            }
            if (_AllowExport == null)
            {
            }
            return _AllowExport.GetValueOrDefault();
        }

        bool? _AllowScan = null;
        public bool AllowScan(object parent)
        {
            if (typeof(BaseEntity).IsAssignableFrom(DataType))
            {
                if (DataType.Meta().QRCode)
                {
                    if (DataType == typeof(DynamicEntity))
                    {
                        _AllowScan = false;
                    }
                    else
                    {
                        _AllowScan = true;
                    }
                }
            }
            if (_AllowScan == null)
            {
                _AllowScan = false;
            }
            return _AllowScan.GetValueOrDefault();
        }

        bool? _AllowImport = null;
        public bool AllowImport(object parent)
        {
            _AllowImport = false;
            if (typeof(BaseEntity).IsAssignableFrom(DataType))
            {
                if (DataType.HasCreatePermissions(Session) && DataType.Meta().CanBeImported)
                {
                    if (DataType == typeof(DynamicEntity))
                    {
                        _AllowImport = true;
                    }
                    else
                    {
                        if (DataType.Meta().CanBeCreated)
                        {
                            if (parent != null)
                            {
                                var parentLogic = parent.GetType().GetBaseEntityLogic();
                                var childLogic = DataType.GetBaseEntityLogic();
                                if (parentLogic.CanCreateChild(Session, parent as BaseEntity, DataType) && childLogic.CanCreateWithParent(Session, parent as BaseEntity))
                                {
                                    _AllowImport = true;
                                }
                                else
                                {
                                    _AllowImport = false;
                                }
                            }
                            _AllowImport = true;
                        }
                    }
                }
            }
            if (_AllowImport == null)
            {

            }
            return _AllowImport.GetValueOrDefault();
        }

        public bool CanEditProperty(string prop, object model)
        {
            if (DataType == typeof(DynamicEntity))
            {
                return false;
            }
            else
            {
                return model.GetType().GetProperty(prop).IsEditable(Session);
            }
        }

        Dictionary<string, string> _HeadingIcon = new Dictionary<string, string>();
        public string HeadingIcon(string field)
        {
            if(!_HeadingIcon.ContainsKey(field))
            {
                if (DataType == typeof(DynamicEntity))
                {
                    var m = Data.FirstOrDefault() as DynamicEntity;
                    if (m != null)
                    {
                        var dType = m.Type;
                        var props = Session.Data.Set<DynamicPropertyDefinition>().Where(w => w.Parent.Definition.Id == dType.Id).ToList();
                        var dProp = props.SingleOrDefault(s => s.Id.ToString() == field);
                        _HeadingIcon[field] = dProp.Icon;
                    }
                    else
                    {
                        _HeadingIcon[field] = "";
                    }
                }
                else
                {
                    var prop = Properties.FirstOrDefault(s => s.Name == field);
                    if (prop != null)
                    {
                        _HeadingIcon[field] = prop.Meta().Icon;
                    }
                    else
                    {
                        _HeadingIcon[field] = field.AddSpaces();
                    }
                }
            }
            return _HeadingIcon[field];
        }

        List<string> _sortableProperties;
        public List<string> SortableProperties
        {
            get
            {
                if (_sortableProperties != null) { return _sortableProperties; }

                if (DataType != null && DataType.BaseType == typeof(BaseEntity))
                {
                    var sortable = DynamicQueries.SortableFields(DataType);
                    _sortableProperties = sortable.Select(s => s.Name).ToList();
                }
                else
                {
                    _sortableProperties = FieldList;
                }

                return _sortableProperties;
            }
        }

        public void PrevPage()
        {
            if (Page > 0)
            {
                Page = Page - 1;
            }
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
        }


        public void SetPage(int page)
        {
            Page = page;
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
        }

        public void NextPage()
        {
            if (Page < TotalPages)
            {
                Page = Page + 1;
            }
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
        }

        public void FirstPage()
        {
            Page = 0;
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
        }

        public void LastPage()
        {
            Page = TotalPages - 1;
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
        }

        public IQueryable<object> GetPage()
        {
            var skip = Page * Pagesize;
            var ret = Models.Skip(skip).Take(Pagesize);
            Q = ret.ToQueryString();
            return ret;
        }

        int _totalRecord = -1;
        public int TotalRecords
        {
            get
            {
                if (_totalRecord != -1) { return _totalRecord; }
                _totalRecord = Data.Count();
                return _totalRecord;
            }
        }

        public void QueryChanged()
        {
            _totalfilteredrecords = -1;
        }

        //smelly
        int _totalfilteredrecords = -1;
        public int TotalFilteredRecords
        {
            get
            {
                if(_totalfilteredrecords == -1)
                {
                    _totalfilteredrecords =  Models.Count();
                }
                return _totalfilteredrecords;
            }
        }

        public int TotalPages
        {
            get
            {
                var pages = (decimal)TotalFilteredRecords / (decimal)Pagesize;
                var pagesint = (int)pages;
                if (pages > pagesint) { return pagesint + 1; }
                return pagesint;
            }
        }

        public bool MorePages
        {
            get
            {
                if (TotalPages > Page)
                {
                    return true;
                }
                return false;
            }
        }

        public List<PropertyInfo> ExportFields = new List<PropertyInfo>();
        public bool IsExporting { get; set; }
        public string ExportStatusMessage { get; set; }

        public byte[] Export()
        {
            IsExporting = true;
            try
            {
                //public static IQueryable<TEntity> FromSqlRaw<TEntity>(this DbSet<TEntity> source, [NotParameterized] string sql, params object[] parameters)
                var records = new List<object>();

                ExportStatusMessage = "Loading data..";
                if (ExportType == ExportOptionsTypes.AllRecords)
                {
                    var select = "new { " + String.Join(", ", ExportFields.Select(s => s.Name + " = " + s.Name)) + "}";
                    var selected = Models.Take(20000);
                    records = selected.ToList().Select(s => s.FilteredObject(String.Join(",", ExportFields.Select(s => s.Name)))).ToList();
                }
                if (ExportType == ExportOptionsTypes.PageRange)
                {
                    var skip = Pagesize * StartPage;
                    var take = (EndPage - StartPage) * Pagesize;
                    var select = "new { " + String.Join(", ", ExportFields.Select(s => s.Name + " = " + s.Name)) + "}";
                    var selected = Models.Skip(skip).Take(take);
                    records = selected.ToList().Select(s => s.FilteredObject(String.Join(",", ExportFields.Select(s => s.Name)))).ToList();
                }
                if (ExportType == ExportOptionsTypes.RecordRange)
                {
                    var select = "new { " + String.Join(", ", ExportFields.Select(s => s.Name + " = " + s.Name)) + "}";
                    var selected = Models.Skip(StartingRecordIndex).Take(NumberOfRecords);
                    records = selected.ToList().Select(s => s.FilteredObject(String.Join(",", ExportFields.Select(s => s.Name)))).ToList();
                }
                if (ExportFormat == ExportFormats.JSONDocument)
                {
                    ExportStatusMessage = "Rendering JSON Document..";
                    var json = Newtonsoft.Json.JsonConvert.SerializeObject(records, Newtonsoft.Json.Formatting.Indented);
                    IsExporting = false;
                    return Encoding.ASCII.GetBytes(json);
                }
                if (ExportFormat == ExportFormats.CSVSpreadsheet)
                {
                    ExportStatusMessage = "Rendering CSV Spreadsheet..";
                    var csvData = Csv.RenderToCsv(records);
                    IsExporting = false;
                    return Encoding.ASCII.GetBytes(csvData);
                }
                if (ExportFormat == ExportFormats.HTMLDocument || /* ExportFormat == ExportFormats.PDFDocument ||*/ ExportFormat == ExportFormats.Print)
                {
                    if (ExportFormat == ExportFormats.HTMLDocument)
                    {
                        ExportStatusMessage = "Rendering HTML Document..";
                    }
                    // if (ExportFormat == ExportFormats.PDFDocument)
                    //  {
                    //      ExportStatusMessage = "Rendering PDF Document..";
                    //  }
                    //  if (ExportFormat == ExportFormats.PDFDocument)
                    // {
                    //     ExportStatusMessage = "Generating printable table..";
                    //  }

                    var table = Html.RenderToTable(records, ExportFields, DataType.Meta().Name + " Export");

                    if (ExportFormat == ExportFormats.HTMLDocument || ExportFormat == ExportFormats.Print)
                    {
                        IsExporting = false;
                        return Encoding.ASCII.GetBytes(table);
                    }
                    else
                    {
                        IsExporting = false;
                        return PDF.HtmlToPDF(table);
                    }
                }
                if (ExportFormat == ExportFormats.TextFile)
                {
                    ExportStatusMessage = "Rendering Text File..";
                    var textData = Text.RenderToTextFile(records, ExportFields);
                    IsExporting = false;
                    return Encoding.ASCII.GetBytes(textData);
                }
                /*
                if (ExportFormat == ExportFormats.ExcelSpreadsheet)
                {
                    ExportStatusMessage = "Rendering Excel Spreadsheet..";
                    var ret = Excel.ToExcel(records);
                    IsExporting = false;
                    return ret;
                }
                if (ExportFormat == ExportFormats.WordDocument)
                {
                    ExportStatusMessage = "Rendering Word Document..";
                    var ret = Word.RenderToWordDocument(records, ExportFields, DataType.Meta().Name + " Export");
                    IsExporting = false;
                    return ret;
                }*/
            }
            catch (Exception e)
            {

            }
            ExportStatusMessage = "Rendering Complete!";
            IsExporting = false;
            return null;
        }

        [PropMeta(Icon = "fad fa-file")]
        public ExportFormats ExportFormat { get; set; }
        public enum ExportFormats
        {
            //  [PropMeta(Icon = "fal fa-file-pdf")]
            //  PDFDocument,
            [PropMeta(Icon = "fal fa-file-csv")]
            CSVSpreadsheet,
            //  [PropMeta(Icon = "fal fa-file-excel")]
            //  ExcelSpreadsheet,
            // [PropMeta(Icon = "fal fa-file-word")]
            //  WordDocument,
            [PropMeta(Icon = "fab fa-js-square")]
            JSONDocument,
            [PropMeta(Icon = "fal fa-file-alt")]
            TextFile,
            [PropMeta(Icon = "fal fa-code")]
            HTMLDocument,
            [PropMeta(Icon = "fal fa-print")]
            Print,
        }

        public string ExportExtension()
        {
            switch (ExportFormat)
            {
                case ExportFormats.CSVSpreadsheet:
                    return "csv";
                //  case ExportFormats.ExcelSpreadsheet:
                //      return "xlsx";
                // case ExportFormats.WordDocument:
                //     return "docx";
                // case ExportFormats.PDFDocument:
                //     return "pdf";
                case ExportFormats.JSONDocument:
                    return "json";
                case ExportFormats.TextFile:
                    return "txt";
                case ExportFormats.Print:
                    return "prt";
                case ExportFormats.HTMLDocument:
                    return "html";
            }
            return null;
        }

        [PropMeta(Icon = "fad fa-cog")]
        public ExportOptionsTypes ExportType { get; set; }

        public int StartPage { get; set; }
        public int EndPage { get; set; }
        public int StartingRecordIndex { get; set; }
        public int NumberOfRecords { get; set; }
        public DynamicDefinition DynamicType { get; internal set; }
        public List<ListingReport> QuickFilters { get; set; } = new List<ListingReport>();
        public Dictionary<string, List<ListItem>> CachedLists = new Dictionary<string, List<ListItem>>();

        public enum ExportOptionsTypes
        {
            [PropMeta(Icon = "fad fa-asterisk")]
            AllRecords,
            [PropMeta(Icon = "fad fa-clipboard-list")]
            PageRange,
            [PropMeta(Icon = "fad fa-brackets")]
            RecordRange,
        }
    }
}
