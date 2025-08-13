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
using MoltenCore.Web.UI.Components.Core;
using MoltenCore.Web.UI.Components.Core.ListingView;
using System.Diagnostics;
using System.Threading;
using System.Data.SqlTypes;

namespace MoltenCore.Web.UI.ViewContext
{
    public class ListingViewContext2
    {
        public ListingViewDisplayMode DisplayMode { get; set; }
        public bool Archive { get; set; }
        public IQueryable<object> Data { get; set; }
        public MoltenCore.Logic.ListingReport SystemDefinedQuickFilter { get; set; }
        ISessionService Session { get; set; }
        public string BeforeCreateEntity { get; set; } = null;
        public ListingViewContext2(string fields, string optionalFields, string listFields, IQueryable<object> models, Type dataType, ISessionService session, string beforeCreateEntity)
        {

            DataType = dataType;
            BeforeCreateEntity = beforeCreateEntity;
            if (dataType != null)
            {
                if (IsBaseEntityType)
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
            // ----- Perubahan Penting di Sini -----
            // Lakukan eager loading untuk properti navigasi yang digunakan sebagai filter
            // Anda perlu tahu tipe `TEntity` yang sebenarnya untuk menggunakan Include<TEntity, TProperty>()
            // Asumsikan `models` adalah IQueryable<TEntity> di mana TEntity adalah `DataType`

            IQueryable<object> loadedModels = models;

            // Periksa apakah DataType adalah BaseEntity atau turunannya
            if (typeof(BaseEntity).IsAssignableFrom(dataType))
            {
                // Mendapatkan semua properti yang AllowFiltering dan juga merupakan BaseEntity
                var filterableNavigationProperties = dataType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => typeof(BaseEntity).IsAssignableFrom(p.PropertyType) && p.Meta().AllowFiltering && !p.Meta().Private)
                    .ToList();

                // castedModels awalnya adalah IQueryable<object> jika models memang IQueryable<object>
                // atau akan menjadi IQueryable (non-generic) setelah CastToGenericIQueryable.
                // Mari kita pastikan tipe castedModels adalah IQueryable<object> setelah langkah pertama ini.
                IQueryable<object> castedModelsObject = loadedModels.CastToGenericIQueryable(dataType).Cast<object>(); // Cast tambahan ke IQueryable<object> di sini

                foreach (var prop in filterableNavigationProperties)
                {
                    // Panggil DynamicInclude sebagai metode ekstensi pada castedModelsObject
                    castedModelsObject = castedModelsObject.DynamicInclude(prop.Name).Cast<object>(); // Dan pastikan hasilnya tetap IQueryable<object>
                }
                loadedModels = castedModelsObject; // Set kembali ke IQueryable<object> jika perlu
            }
            else
            {
                // Jika bukan BaseEntity, tetap gunakan models asli atau lakukan penanganan lain
                loadedModels = models;
            }
            Data = loadedModels;
            //Data = models;
            Fields = String.Join(",", allFields);
            ShowActions = true;
            EnabledColumns = fields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            ListColumns = listFields.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();

            if (dataType?.Meta().AutoSortBy != null)
            {
                var sort = TypeMeta.AutoSortBy;
                if (dataType.GetProperties().Select(s => s.Name).Contains(sort))
                {
                    SortingField = sort;
                    Descending = TypeMeta.SortDescending;
                }
            }
        }


        public List<FilterItem> _Filters;
        public List<FilterItem> Filters
        {
            //get
            //{
            //    if (_Filters != null) { return _Filters; }
            //    _Filters = DynamicQueries.Filters(DataType, Session).Where(
            //        w => DataType.GetProperty(w.PropertyName).Meta().AllowFiltering && !DataType.GetProperty(w.PropertyName).Meta().Private).ToList();
            //    return _Filters;
            //}
            get
            {
                if (_Filters != null) return _Filters;

                _Filters = DynamicQueries.Filters(DataType, Session)
                    .Where(w =>
                    {
                        var property = DataType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy)
                                               .FirstOrDefault(p => p.Name == w.PropertyName);

                        if (property == null) return false;

                        var meta = property.Meta();
                        return meta != null && meta.AllowFiltering && !meta.Private;
                    })
                    .ToList();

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
        // UPDATE: 18-7-2025 Fix Bug
        // System.ObjectDisposedException: Cannot access a disposed object.
        // Models Getter with SQL Null Safety
        // by Nur Cholis
        public IQueryable<object> Models
        {
            get
            {
                try
                {
                    var ret = Data;
                    if (IsBaseEntityType && Archive)
                    {
                        ret = ret.IgnoreQueryFilters().Cast<BaseEntity>()
                                .Where(w => w != null && w.Tenant != null && w.Tenant.Id == Session.Data.TenantId && w.Meta.Archived == true)
                                .CastReflected(DataType);
                    }
                    if (SystemDefinedQuickFilter != null)
                    {
                        ret = SystemDefinedQuickFilter.Report(Session);
                    }
                    foreach (var field in EnabledColumns)
                    {
                        var property = DataType.GetProperty(field);
                        if (property != null && typeof(BaseEntity).IsAssignableFrom(property.PropertyType) &&
                            property.GetCustomAttribute(typeof(System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute)) == null)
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
                    return ret;
                }
                catch (SqlNullValueException ex)
                {
                    Console.WriteLine($"❌ SqlNullValueException in Models: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Exception in Models: {ex.Message}");
                }
                return Enumerable.Empty<object>().AsQueryable();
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
            if (model is ListingViewModel.PageItem)
            {
                (model as ListingViewModel.PageItem).Selected = true;
            }
        }
        public void DeselectItem(object model)
        {
            if (Selected.Contains(model))
            {
                Selected.Remove(model);
            }

            if (model is ListingViewModel.PageItem)
            {
                (model as ListingViewModel.PageItem).Selected = false;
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

        public async Task Sort(string field)
        {
            if (field == SortingField)
            {
                Descending = !Descending;
            }
            SortingField = field;
            ViewModel.CurrentPage = new List<ListingViewModel.PageItem>();
            await UpdateViewModel();
            await View.UpdateUI();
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

        public class ItemActionsCache
        {
            public object Model { get; set; }
            public List<ActionsItem> Actions { get; set; }
        }
        public Dictionary<object, ItemActionsCache> ActionCache = new Dictionary<object, ItemActionsCache>();
        IBaseEntityLogic _Logic;
        IBaseEntityLogic EntitiyLogic
        {
            get
            {
                if (_Logic != null) { return _Logic; }
                if (IsBaseEntityType)
                {
                    _Logic = DataType.GetBaseEntityLogic();
                    return _Logic;
                }
                return null;
            }
        }
        TypeMeta _TypeMeta;
        public TypeMeta TypeMeta
        {
            get
            {
                if (_TypeMeta != null)
                {
                    return _TypeMeta;
                }

                _TypeMeta = DataType.Meta();
                return _TypeMeta;
            }
        }

        bool? CanView;
        bool? CanEdit;
        bool? CanDeleteMine;
        bool? CanDeleteAny;

        public List<ActionsItem> GetActions(object model, ISessionService session)
        {
            try
            {
                Trace.WriteLine("Get Actions");
                if (ActionCache.ContainsKey(model))
                {
                    Trace.WriteLine("Get Actions : Found cache");
                    return ActionCache[model].Actions;
                }

                var ret = new List<ActionsItem>();
                if (IsBaseEntityType)
                {
                    if (!TypeMeta.DisableDetailsPage)
                    {
                        if (CanView == true || (EntitiyLogic.CanViewDetails(session, model as BaseEntity)))
                        {
                            Trace.WriteLine("Get Actions : Can View");
                            CanView = true;
                            var url = this.EntitiyLogic.Url(session, model as BaseEntity);
                            if (url != null)
                            {
                                ret.Add(new ActionsItem()
                                {
                                    Icon = WebIcon.Duotone.play,
                                    Name = "View",
                                    Url = url,
                                    Description = "View this items 'Details' page."
                                });
                            }
                        }
                    }

                    if (CanEdit == true || (TypeMeta.CanBeEdited && DataType.HasEditPermissions(session)))
                    {
                        CanEdit = true;
                        Trace.WriteLine("Get Actions : Can Edit");
                        ret.Add(new ActionsItem()
                        {
                            Icon = WebIcon.Duotone.pencil,
                            Name = "Edit",
                            Type = ActionsItem.TableActionsType.QuickEdit,
                            Description = "Quickly edit key fields from your current location."
                        });
                        if (!TypeMeta.DisableDetailsPage && (IsBaseEntityType))
                        {
                            Trace.WriteLine("Get Actions : Can Preview");
                            ret.Add(new ActionsItem()
                            {
                                Icon = WebIcon.Duotone.Browser,
                                Name = "Preview",
                                Type = ActionsItem.TableActionsType.QuickView,
                                Description = "View this items 'Details' page from your current location."
                            });
                        }
                    }

                    if (CanDeleteAny == null)
                    {
                        Trace.WriteLine("Get Actions : Can Delete any");
                        CanDeleteAny = DataType.HasDeletePermissions(session);
                    }

                    if (CanDeleteMine == null)
                    {
                        Trace.WriteLine("Get Actions : Can delete mine");
                        CanDeleteMine = DataType.HasDeleteMinePermissions(session);
                    }

                    if (CanDeleteMine == true || CanDeleteAny == true)
                    {
                        Trace.WriteLine("Get Actions : Can be deleted");
                        if (EntitiyLogic.CanBeDeleted(session, model as BaseEntity))
                        {
                            if (!CanDeleteAny == false && ((BaseEntity)model).Creator?.Id != session.CurrentUser.Id)
                            {

                            }
                            else
                            {
                                Trace.WriteLine("Get Actions : Can Delete Action");
                                ret.Add(new ActionsItem()
                                {
                                    Icon = WebIcon.Duotone.Trash,
                                    Name = "Delete",
                                    Type = ActionsItem.TableActionsType.Delete,
                                    Description = "Delete this item and any child items linked to it."
                                });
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
                            ret.Add(new ActionsItem()
                            {
                                Icon = WebIcon.Duotone.play,
                                Name = "View",
                                Url = url,
                                Description = "View this items 'Details' page."
                            });
                        }
                    }
                }

                ActionCache[model] = new ItemActionsCache() { Model = model, Actions = ret };

                return ret;
            }
            catch
            {

            }

            return new List<ActionsItem>();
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
                        if (TypeMeta.GranularPermissions)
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
        // UPDATE: 18-7-2025 Fix Bug
        // System.ObjectDisposedException: Cannot access a disposed object.
        // DataType Getter with Null Safety 
        // by Nur Cholis
        public Type DataType
        {
            get
            {
                try
                {
                    if (_datatype == null && Data != null && Data.Any())
                    {
                        var first = Data.FirstOrDefault();
                        if (first != null)
                        {
                            _datatype = first.GetType();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Error resolving DataType: {ex.Message}");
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

        bool? _IsBaseEntityType;
        public bool IsBaseEntityType
        {
            get
            {
                if (_IsBaseEntityType != null) { return _IsBaseEntityType.GetValueOrDefault(); }
                _IsBaseEntityType = typeof(BaseEntity).IsAssignableFrom(DataType ?? typeof(string));
                return _IsBaseEntityType.GetValueOrDefault();
            }
        }
        public Dictionary<string, PropertyInfo> PropertyCache = new Dictionary<string, PropertyInfo>();

        // UPDATE: 18-7-2025 Fix Bug
        // System.ObjectDisposedException: Cannot access a disposed object.
        // GetFieldValue with SQL Null Safety
        // by Nur Cholis
        public object GetFieldValue(string field, object model)
        {
            try
            {
                PropertyInfo prop = null;
                var target = model;

                // Untuk DynamicEntity (non BaseEntity)
                if (!IsBaseEntityType && DataType == typeof(DynamicEntity))
                {
                    (model as DynamicEntity)?.DynamicLogic(Session).InitializeProperties();
                    var def = (model as DynamicEntity)?.Properties?.FirstOrDefault(s => s.Property?.Id.ToString() == field);
                    prop = def?.GetProperty();
                    target = def;
                }
                else
                {
                    if (PropertyCache.ContainsKey(field))
                    {
                        prop = PropertyCache[field];
                    }
                    else
                    {
                        prop = DataType?.GetProperty(field);
                        if (prop != null)
                            PropertyCache[field] = prop;
                    }
                }

                if (prop == null)
                {
                    Console.WriteLine($"⚠️ GetFieldValue: Property not found for field '{field}'");
                    return "...";
                }

                // Lazy-load navigation property jika BaseEntity
                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                {
                    if (prop.GetCustomAttribute(typeof(System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute)) == null)
                    {
                        if (IsBaseEntityType && target != null)
                        {
                            var entry = Session.Data.Entry(target);
                            if (!entry.Navigation(field).IsLoaded)
                                entry.Navigation(field).Load();
                        }
                    }
                }

                var val = prop.GetValue(target);

                // Handle nilai null dan DBNull
                if (val == DBNull.Value || val == null)
                {
                    if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                        return 0m;
                    if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                        return 0;
                    return "...";
                }

                // DictionaryItem support
                if (prop.IsDictionary())
                {
                    var dict = val as DictionaryItem;
                    if (dict != null)
                    {
                        return $"<i style='width:15px;' class='{dict.Icon}'></i> {dict.Name}";
                    }
                    return "...";
                }

                // MultiSelect field support
                if (prop.IsMultiSelect())
                {
                    var raw = val as string;
                    if (raw != null)
                    {
                        List<ListItem> items = new();
                        if (!CachedLists.TryGetValue(prop.Name, out items))
                        {
                            items = EntitiyLogic.GetDropdownDataSource(Session, target as BaseEntity, prop.Name);
                            CachedLists[prop.Name] = items;
                        }

                        if (items.Any())
                        {
                            return string.Join(" ",
                                items.Where(w => raw.Contains(w.Value?.ToString()))
                                    .Select(s => $"<span class='badge badge-sm badge-primary'>{s.Title}</span>")
                            );
                        }
                    }
                    return "...";
                }

                // Tipe waktu
                if (prop.PropertyType == typeof(TimeSpan) || prop.PropertyType == typeof(TimeSpan?))
                {
                    return ((TimeSpan)val).ToReadableTimespan();
                }

                if (prop.IsDate() && val != null)
                {
                    return ((DateTime)val).ToString("dd/MM/yyyy");
                }

                if (prop.IsTime() && val != null)
                {
                    return ((DateTime)val).ToString("HH:mm");
                }

                if (prop.IsDropDown() && IsBaseEntityType)
                {
                    if (val is BaseEntity be)
                        return be;

                    List<ListItem> items;
                    if (!CachedLists.TryGetValue(prop.Name, out items))
                    {
                        items = EntitiyLogic.GetDropdownDataSource(Session, model as BaseEntity, field);
                        CachedLists[prop.Name] = items;
                    }

                    var item = items.FirstOrDefault(i => i.Value?.ToString() == val?.ToString());
                    return item?.Title ?? "...";
                }

                // Enum formatting
                if (val.GetType().IsEnum)
                {
                    return val.ToString().AddSpaces();
                }

                // Boolean badge
                if (prop.Isbool())
                {
                    var boolStyle = prop.BoolStyle();
                    var icon = ((bool)val) ? "fad fa-check-circle" : "fad fa-times-circle";
                    var color = ((bool)val) ? "success" : "danger";
                    if (DisplayMode == ListingViewDisplayMode.List)
                        icon = icon.Replace("-circle", "");

                    return $"<div style='width:100%;text-align:center;'><i class='text-{color} {icon}'></i></div>";
                }

                // Percent formatting
                if (prop.IsPercent())
                {
                    var pct = Convert.ToDouble(val);
                    pct = Math.Round(pct, 2);
                    if (DisplayMode == ListingViewDisplayMode.List)
                        return pct + "%";

                    return $"<div style='background-color: #343a40b5;' class=\"progress\"><div class=\"progress-bar\" role=\"progressbar\" style=\"width: {pct}%; height: 16px;\" aria-valuenow=\"{pct}\" aria-valuemin=\"0\" aria-valuemax=\"100\"><strong style='font-size: 10px;margin-left: 3px;'>{pct}%</strong></div></div>";
                }

                if (prop.IsIcon())
                    return $"<i class='{val}'></i>";

                if (prop.IsColor())
                    return $"<i class='fad fa-square' style='font-size:18px;color:{val ?? "#c1c1c1"};'></i>";

                if (prop.IsCurrency())
                    return Settings.Current().Platform.Currency + (val?.ToViewString() ?? "...");

                // Default
                return val?.ToViewString() ?? "...";
            }
            catch (Exception e)
            {
                Console.WriteLine($"⚠️ GetFieldValue ERROR - Field: {field}, Model: {model?.GetType().Name}, Error: {e.Message}");
                return "ERROR";
            }
        }

        Dictionary<string, string> _FriendlyFieldName = new Dictionary<string, string>();
        public string FriendlyFieldName(string field)
        {
            if (!_FriendlyFieldName.ContainsKey(field))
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
            if (IsBaseEntityType)
            {
                if (DataType.HasCreatePermissions(Session))
                {
                    var entity = parent as BaseEntity;

                    if (entity != null)
                    {
                        var entityType = entity.GetType();
                        var entityName = entityType.Name;

                        if (entityName == "ProcessFlowBuilder")
                        {
                            var isJobRequestProperty = entityType.GetProperty("IsJobRequest");

                            if (isJobRequestProperty != null)
                            {
                                var isJobRequestValue = isJobRequestProperty.GetValue(entity);

                                if (isJobRequestValue is bool boolValue)
                                {
                                    _AllowCreate = !boolValue;
                                    return _AllowCreate.GetValueOrDefault();
                                }
                                else
                                {
                                    Trace.WriteLine("Property 'IsJobRequest' is NOT of type bool.");
                                }
                            }
                            else
                            {
                                Trace.WriteLine("Property 'IsJobRequest' NOT FOUND on entity.");
                            }
                        }
                        //else
                        //{
                        //    Trace.WriteLine("Entity is not of type 'ProcessFlowBuilder'. Proceeding with default logic.");
                        //}
                    }
                    else
                    {
                        Trace.WriteLine("Entity is NOT BaseEntity (cast failed).");
                    }

                    _AllowCreate = EntitiyLogic.AllowListingCreate(Session, parent as BaseEntity);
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
            if (IsBaseEntityType)
            {
                if (DataType.HasViewPermissions(Session))
                {
                    _AllowExport = TypeMeta.CanBeExported;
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
            if (IsBaseEntityType)
            {
                if (TypeMeta.QRCode)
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
            if (IsBaseEntityType)
            {
                if (DataType.HasCreatePermissions(Session) && TypeMeta.CanBeImported)
                {
                    if (DataType == typeof(DynamicEntity))
                    {
                        _AllowImport = true;
                    }
                    else
                    {
                        if (TypeMeta.CanBeCreated)
                        {
                            if (parent != null)
                            {
                                var parentLogic = parent.GetType().GetBaseEntityLogic();
                                if (parentLogic.CanCreateChild(Session, parent as BaseEntity, DataType) && EntitiyLogic.CanCreateWithParent(Session, parent as BaseEntity))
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

        Dictionary<string, bool> PermCache = new Dictionary<string, bool>();
        public bool CanEditProperty(string prop, object model)
        {
            if (PermCache.ContainsKey(prop))
            {
                return PermCache[prop];
            }
            if (DataType == typeof(DynamicEntity))
            {
                return false;
            }
            else
            {
                var ret = model.GetType().GetProperty(prop).IsEditable(Session);
                PermCache[prop] = ret;
                return ret;
            }
        }

        Dictionary<string, string> _HeadingIcon = new Dictionary<string, string>();
        public string HeadingIcon(string field)
        {
            if (!_HeadingIcon.ContainsKey(field))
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
            ViewModel.CurrentPage = new List<ListingViewModel.PageItem>();
        }


        public void SetPage(int page)
        {
            Page = page;
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
            ViewModel.CurrentPage = new List<ListingViewModel.PageItem>();
        }

        public void NextPage()
        {
            if (Page < TotalPages)
            {
                Page = Page + 1;
            }
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
            ViewModel.CurrentPage = new List<ListingViewModel.PageItem>();
        }

        public void FirstPage()
        {
            Page = 0;
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
            ViewModel.CurrentPage = new List<ListingViewModel.PageItem>();
        }

        public void LastPage()
        {
            Page = TotalPages - 1;
            Math.Min(Page, TotalPages - 1);
            Math.Max(0, Page);
            ViewModel.CurrentPage = new List<ListingViewModel.PageItem>();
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
                if (_totalfilteredrecords == -1)
                {
                    _totalfilteredrecords = Models.Count();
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

                    var table = Html.RenderToTable(records, ExportFields, TypeMeta.Name + " Export");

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
                if (ExportFormat == ExportFormats.ExcelSpreadsheet)
                {
                    ExportStatusMessage = "Rendering Excel Spreadsheet..";
                    var ret = Excel.ToExcel(records);
                    IsExporting = false;
                    return ret;
                }
                /*
                if (ExportFormat == ExportFormats.WordDocument)
                {
                    ExportStatusMessage = "Rendering Word Document..";
                    var ret = Word.RenderToWordDocument(records, ExportFields, TypeMeta.Name + " Export");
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
            [PropMeta(Icon = "fal fa-file-excel")]
            ExcelSpreadsheet,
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
                case ExportFormats.ExcelSpreadsheet:
                    return "xlsx";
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

        public async Task SwitchViewMode(ListingViewDisplayMode mode)
        {
            DisplayMode = mode;
            Pagesize = 15;
            ViewModel.IsBusy = true;
            //await Listing.UpdateUI(1);
            Page = 0;
            await UpdateViewModel();
            ViewModel.IsBusy = false;
            View.UpdateUI(1);
        }
        public ListingViewComponent2 View { get; set; }
        public void GenerateNewUrl()
        {
            if (!ViewModel.Modal)
            {
                var qs = GenerateQueryString();
                var url = new Uri(View.NavigationManager.Uri);
                if (View.Utility.Parent != null && View.Utility.Parent is DetailsViewComponent)
                {
                    var d = View.Utility.Parent as DetailsViewComponent;
                    var tabno = d.SelectedTab;
                    qs = qs + "&tab=" + tabno;
                }
                View.NavigationManager.NavigateTo(url.AbsolutePath + qs, false);
            }
        }
        public List<int> PaginationItems()
        {
            var allNumbers = new List<int>();
            int i = 0;
            var tot = TotalPages;
            while (i < tot)
            {
                allNumbers.Add(i);
                i++;
            }
            var rightoffset = 3 - Page;
            if (rightoffset < 1) { rightoffset = 1; }

            return allNumbers.Where(w => w > (Page - 3) && w < (Page + 3) + rightoffset).ToList();
        }

        public async Task UpdateViewModel()
        {
            Trace.WriteLine("Starting listing view model update.");
            var start = DateTime.Now;
            if (ViewModel.Toolbar == null)
            {
                ViewModel.Toolbar = new ListingViewModel.ToolbarState();
                ViewModel.Toolbar.Add = AllowCreate(View.ParentModel);
                ViewModel.Toolbar.Scan = AllowScan(View.ParentModel);
                ViewModel.Toolbar.Export = AllowExport(View.ParentModel);
                ViewModel.Toolbar.Import = AllowImport(View.ParentModel);
                ViewModel.Toolbar.Filter = Filters.Any();
                ViewModel.Toolbar.QuickFilter = QuickFilters.Any();
                ViewModel.Toolbar.ViewMode = !View.BlockDisplayModeChange;
                ViewModel.Toolbar.Reload = true;
                ViewModel.Toolbar.Search = true;
            }

            if (ViewModel.Columns == null || !ViewModel.Columns.Any())
            {
                foreach (var column in EnabledColumns)
                {
                    var propInfo = Properties.FirstOrDefault(s => s.Name == column);
                    ViewModel.Columns.Add(new ListingViewModel.TableColumnDef()
                    {
                        Name = FriendlyFieldName(column),
                        Key = column,
                        Icon = HeadingIcon(column),
                        CanSort = SortableProperties.Contains(column),
                        Index = EnabledColumns.IndexOf(column),
                        IsSorted = SortingField == column,
                        Property = propInfo
                    });
                }
            }

            if (ViewModel.CurrentPage == null || !ViewModel.CurrentPage.Any())
            {
                ViewModel.CurrentPage = new List<ListingViewModel.PageItem>();

                var getModelsStart = DateTime.Now;
                var pageModels = GetPage().ToList();
                Trace.WriteLine("getModelsStart: " + (DateTime.Now - getModelsStart).TotalMilliseconds);

                var getPagesStart = DateTime.Now;
                ViewModel.PaginationItems = PaginationItems();
                Trace.WriteLine("getPagesStart: " + (DateTime.Now - getPagesStart).TotalMilliseconds);

                var counters = new List<EntityListCounter>();
                if (IsBaseEntityType)
                {
                    var getCountersStart = DateTime.Now;
                    try
                    {
                        var ids = pageModels.Cast<BaseEntity>().ToList();
                        counters = new UIFactory().EntityListCounters(Session, DataType.Name, ids);
                    }
                    catch { }
                    Trace.WriteLine("getCountersStart: " + (DateTime.Now - getCountersStart).TotalMilliseconds);
                }
                var showAvatar = TypeMeta.Avatar;
                var disableDetails = TypeMeta.DisableDetailsPage;
                var tasks = new List<Task>();
                var metaName = TypeMeta.Name;
                foreach (var item in pageModels)
                {
                    var s = DateTime.Now;
                    Trace.WriteLine("Started item. ");

                    var newModel = new ListingViewModel.PageItem();
                    ViewModel.CurrentPage.Add(newModel);

                    if (item == null) { continue; }
                    newModel.Data = item;
                    newModel.Selected = Selected.Contains(item);

                    Trace.WriteLine("loading actions. ");
                    try
                    {
                        var sw = DateTime.Now;
                        newModel.Actions = GetActions(item, Session);
                        var dur2 = DateTime.Now - sw;
                        Trace.WriteLine("Got actions: " + dur2.TotalMilliseconds + "ms");
                    }
                    catch (Exception e)
                    {
                        Trace.Write(e.Message);
                        Trace.Write(e.StackTrace);
                        Trace.Write(e);
                    }

                    newModel.ShowActions = ShowActions;
                    newModel.RowClass = "";
                    newModel.Url = "#";
                    newModel.Counters = new List<ListingViewModel.PageItem.CounterModel>();
                    newModel.DisableDetailsPage = disableDetails;
                    newModel.IsBaseEntity = IsBaseEntityType;
                    newModel.GridMeta = new GridItemMetadata() { Title = item.ToString(), Status = metaName };
                    if (IsBaseEntityType)
                    {
                        Trace.WriteLine("loading basentity parts. ");
                        var e = item as BaseEntity;

                        var indicatorStarts = DateTime.Now;
                        var indicator = EntitiyLogic.TableStatusIndicator(Session, item as BaseEntity);
                        if (indicator != null)
                        {
                            newModel.RowClass = indicator.CssClass;
                        }
                        Trace.WriteLine("indicatorStarts: " + (DateTime.Now - indicatorStarts).TotalMilliseconds);

                        var urlStarts = DateTime.Now;
                        newModel.Url = EntitiyLogic.Url(Session, item as BaseEntity);
                        Trace.WriteLine("urlStarts: " + (DateTime.Now - urlStarts).TotalMilliseconds);

                        var displayModeStarts = DateTime.Now;
                        if (DisplayMode == ListingViewDisplayMode.Grid || DisplayMode == ListingViewDisplayMode.List)
                        {
                            newModel.GridMeta = EntitiyLogic.GridMetatdata(Session, item as BaseEntity, DisplayMode);
                            newModel.ShowAvatar = showAvatar;
                            newModel.DefaultAvatar = EntitiyLogic.DefaultAvatar(Session, item as BaseEntity);
                        }
                        Trace.WriteLine("displayMode: " + (DateTime.Now - displayModeStarts).TotalMilliseconds);

                        Trace.WriteLine("loadig counter parts. ");
                        var countersStarts = DateTime.Now;
                        foreach (var counter in counters)
                        {
                            var row = counter.Rows.FirstOrDefault(f => f.Id == e.Id);
                            if (row != null)
                            {
                                newModel.Counters.Add(new ListingViewModel.PageItem.CounterModel()
                                {
                                    Color = row.Color.ToString().ToLower(),
                                    Badge = row.Badge,
                                    Name = counter.Name,
                                    Icon = counter.Icon,
                                    Counter = counter
                                });
                                Trace.WriteLine("added counter. ");
                            }
                        }
                        Trace.WriteLine("counterStarts: " + (DateTime.Now - countersStarts).TotalMilliseconds);
                    }

                    var columnStarts = DateTime.Now;
                    foreach (var column in ViewModel.Columns)
                    {

                        var sw = DateTime.Now;
                        newModel.Values.Add(new ListingViewModel.PageItem.Value()
                        {
                            ColumnName = column.Name,
                            Content = GetFieldValue(column.Key, item),
                            CanEdit = CanEditProperty(column.Key, item),
                            ColumnKey = column.Key,
                            Icon = column.Icon,
                            Property = column.Property
                        });
                        var dur2 = DateTime.Now - sw;
                        Trace.WriteLine("added column. " + column.Name + " " + dur2.TotalMilliseconds + "ms");
                    }
                    Trace.WriteLine("columnStarts: " + (DateTime.Now - columnStarts).TotalMilliseconds);
                    Trace.WriteLine("Looped item. " + (DateTime.Now - s).TotalMilliseconds + "ms");
                }
            }
            var dur = DateTime.Now - start;
            start = DateTime.Now;
            Trace.WriteLine("Ending listing view model update. " + dur.TotalMilliseconds + "ms");
            await View.UpdateUI();
            dur = DateTime.Now - start;
            Trace.WriteLine("Finished updating ui ." + dur.TotalMilliseconds + "ms");
        }

        public ListingViewModel ViewModel { get; set; } = new ListingViewModel();

        public class ListingViewModel
        {
            public bool Fullscreen { get; set; }
            public List<int> PaginationItems { get; set; } = new List<int>();
            public bool Modal { get; set; }
            public bool IsBusy { get; set; }
            public ToolbarState Toolbar { get; set; }
            public class ToolbarState
            {
                public bool Fullscreen { get; set; }
                public bool Add { get; set; }
                public bool Scan { get; set; }
                public bool Export { get; set; }
                public bool Import { get; set; }
                public bool Filter { get; set; }
                public bool QuickFilter { get; set; }
                public bool ViewMode { get; set; }
                public bool Reload { get; set; }
                public bool Search { get; set; }
            }

            public List<TableColumnDef> Columns = new List<TableColumnDef>();
            public class TableColumnDef
            {
                public string Name { get; set; }
                public string Icon { get; set; }
                public int Index { get; set; }
                public bool CanSort { get; set; }
                public bool IsSorted { get; set; }
                public string Key { get; internal set; }
                public PropertyInfo Property { get; internal set; }
            }

            public List<PageItem> CurrentPage { get; set; } = new List<PageItem>();
            public class PageItem
            {
                public object Data { get; set; }
                public class Value
                {
                    public string ColumnName { get; set; }
                    public object Content { get; set; }
                    public bool CanEdit { get; internal set; }
                    public string ColumnKey { get; internal set; }
                    public string Icon { get; internal set; }
                    public PropertyInfo Property { get; internal set; }
                }
                public bool ShowActions { get; set; }
                public bool Selected { get; set; }
                public List<CounterModel> Counters { get; set; } = new List<CounterModel>();
                public class CounterModel
                {
                    public string Color { get; set; }
                    public string Name { get; set; }
                    public string Icon { get; set; }
                    public string Badge { get; set; }
                    public EntityListCounter Counter { get; internal set; }
                }
                public List<Value> Values { get; set; } = new List<Value>();
                public GridItemMetadata GridData { get; set; }
                public List<ActionsItem> Actions { get; set; } = new List<ActionsItem>();
                public bool LoadActions { get; set; }
                public string RowClass { get; set; }
                public string Url { get; set; }
                public bool DisableDetailsPage { get; set; }
                public bool IsBaseEntity { get; set; }
                public GridItemMetadata GridMeta { get; set; }
                public bool ShowAvatar { get; set; }
                public EntityDefaultAvatar DefaultAvatar { get; set; }
            }
        }
    }
}