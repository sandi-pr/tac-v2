using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using MoltenCore.Utility;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Threading.Tasks;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.DTO;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL.Entities.Owned;

namespace MoltenCore.Web.UI.ViewContext
{
    public class InfoViewContext
    {
        private string InfoFields;
        public  object Model;
        ISessionService Session;
        public int UpdateIntervalSeconds { get; set; } = 3;
        public bool EnableDefaultGenerator { get; set; } = true;
        public Func<ISessionService, BaseEntity, List<EntityStage>> Stages { get; set; } = (session, entity) => { return new List<EntityStage>(); };
        public Action<object, List<InfoViewSection>> GeneratorHook { get; set; }

        public InfoViewContext(string infoFields, BaseEntity model, ISessionService session, Action<object, List<InfoViewSection>> generatorHook = null)
        {
            GeneratorHook = generatorHook;
            Session = session;
            this.InfoFields = infoFields;
            this.Model = model;
            using(var db = session.NewContext())
            {
                var slogic = model.GetBaseEntityLogic();
                Model = slogic.GetModel(db, session, model.Id);
                Sections = GenerateSections(db);
            }

        }

        public InfoViewContext(object model, ISessionService session, Action<object, List<InfoViewSection>> generatorHook = null)
        {
            GeneratorHook = generatorHook;
            Session = session;
            Sections = new List<InfoViewSection>();
            Model = model;
        }

        bool DontUpdate = false;
        public async Task UpdateWithNewContext(BaseComponent component)
        {
            await Task.Run(delegate { 
                if (DontUpdate || Model == null) { return; }
                if (Model != null && Model is BaseEntity)
                {
                    var m = Model as BaseEntity;
                    using (var ctx = Session.NewContext())
                    {
                        var slogic = m.GetBaseEntityLogic();
                        if (ctx != null)
                        {
                            Model = slogic.GetModel(ctx, component.Session, m.Id.ToString());
                            _sections = null;
                            Sections = GenerateSections(ctx);
                        }
                    }
                }
                if (Model != null && Model is DBUser)
                {
                    var m = Model as DBUser;
                    using (var ctx = Session.NewContext())
                    {
                        if (ctx != null)
                        {
                            Model = ctx.SafeUsers.Single(s => s.Id == m.Id);
                            _sections = null;
                            Sections = GenerateSections(ctx);
                        }
                    }
                }
                else if(Model != null)
                {
                    var old_sec = Sections;
                    _sections = null;
                    Sections = GenerateSections(Session.Data);
                    if(Sections == null || Sections.Count == 0)
                    {
                        Sections = old_sec;
                        DontUpdate = true;
                    }
                }
            });           

        }

        public List<InfoViewSection> Sections { get; set; } = new List<InfoViewSection>();

        List<PropertyInfo> _properties;
        public List<PropertyInfo> Properties
        {
            get
            {
                if (_properties != null) { return _properties; }
                if (Model != null)
                {
                    if (InfoFields != null)
                    {
                        var ret = new List<PropertyInfo>();
                        foreach (var f in InfoFields.Split(','))
                        {
                            var prop = Model.GetType().GetProperty(f);
                            if (prop != null)
                            {
                                ret.Add(prop);
                            }

                        }
                        _properties = ret;
                        if(Model is BaseEntity)
                        {
                            _properties = _properties.Where(w => w.HasViewPermissions(Session)).ToList() ;
                        }
                        return _properties;
                    }
                    else
                    {
                        var ret = Model.GetType().GetProperties().ToList();
                        _properties = ret;
                        if (Model is BaseEntity)
                        {
                            _properties = _properties.Where(w => w.HasViewPermissions(Session)).ToList();
                        }
                        return _properties;
                    }
                }
                return new List<System.Reflection.PropertyInfo>();
            }
        }

        List<InfoViewSection> _sections;

        public List<InfoViewSection> GenerateSections(BaseDB db)
        {
            try
            {
                if (db == null)
                {
                    db = Session.Data;
                }

                if (_sections != null)
                {
                    return _sections;
                }

                if (EnableDefaultGenerator)
                {
                    if (Model is DynamicEntity)
                    {
                        var id = (Model as DynamicEntity).Id;
                        var x = db.Set<DynamicEntity>().Include(s => s.Properties).ThenInclude(s => s.Property)
                            .ThenInclude(s => s.Parent).FirstOrDefault(f => f.Id == id);
                        var sections = (Model as DynamicEntity).Properties.GroupBy(g => g.Property.Parent);
                        var dret = new List<InfoViewSection>();
                        var fieldList = InfoFields.Split(',');
                        foreach (var sec in sections.OrderBy(o => o.Key.DisplayOrder))
                        {
                            if (sec.Where(w => w.Property.ShowOnInfo).Any())
                            {
                                var section = new InfoViewSection()
                                    { Name = sec.Key.Name, Icon = WebIcon.FromString(sec.Key.Icon) };
                                dret.Add(section);
                                foreach (var field in sec.OrderBy(o => o.Property.DisplayOrder)
                                             .Where(w => w.Property.ShowOnInfo))
                                {
                                    var item = new InfoViewItem()
                                    {
                                        Title = field.Property.DisplayName,
                                        Icon = WebIcon.FromString(field.Property.Icon),
                                        Data = GetDisplayValue(field.GetProperty(), field, db)
                                    };
                                    section.Items.Add(item);
                                }
                            }
                        }

                        _sections = dret;
                        return _sections;
                    }
                    else
                    {
                        var props = Properties;
                        var groups = props.Select(s => s.Meta().Group ?? "Misc.").Distinct()
                            .OrderByDescending(o => o != "Misc.").ToList();
                        var wideProps = props.Where(w =>
                            w.Meta().ColSpan == 12 || w.IsTextArea() || w.IsHtml() || w.IsMultiSelect() || w.IsTags());
                        var mapProps = props.Where(w => w.PropertyType == typeof(GeoLocation));
                        if (props != null && props.Any())
                        {
                            props = props.Where(w => w.HasViewPermissions(Session)).ToList();
                            props = props.Where(w => !w.IsHidden(Session, Model)).ToList();
                            var sections = props.Where(w => !wideProps.Contains(w) && !mapProps.Contains(w))
                                .Select(g => new { Property = g, Meta = g.Meta() }).GroupBy(g => g.Meta.Group);
                            _sections = sections.Select(s => new InfoViewSection()
                            {
                                Name = s.Key ?? "Misc.",
                                Type = InfoViewSection.SectionType.KeyValue,
                                Icon = WebIcon.FromString(s.FirstOrDefault()?.Meta.GroupIcon ?? "fad fa-info-square"),
                                Items = s.Select(s => s.Property).Select(s => new InfoViewItem()
                                {
                                    Title = s.Meta().DisplayName,
                                    Data = GetDisplayValue(s, Model, db),
                                    Icon = WebIcon.FromString(s.Meta().Icon)
                                }).ToList()
                            }).ToList();

                            var mapSections = mapProps.Select(g => new { Property = g, Meta = g.Meta() });
                            _sections.AddRange(mapSections.Select(s => new InfoViewSection()
                            {
                                Name = s.Meta.DisplayName,
                                Icon = WebIcon.FromString(s.Meta.Icon ?? "fad fa-info-square"),
                                Type = InfoViewSection.SectionType.Map,
                                Items = new List<InfoViewItem>()
                                {
                                    new InfoViewItem()
                                    {
                                        Data = GetDisplayValue(s.Property, Model, db)
                                    }
                                }
                            }));
                            ;

                            var wideSections = wideProps.Select(g => new { Property = g, Meta = g.Meta() })
                                .GroupBy(g => g.Meta.Group);
                            _sections.AddRange(wideSections.Select(s => new InfoViewSection()
                            {
                                Name = s.Key ?? "Misc.",
                                Icon = WebIcon.FromString(s.FirstOrDefault()?.Meta.GroupIcon ?? "fad fa-info-square"),
                                Type = InfoViewSection.SectionType.KeyAboveValue,
                                Wide = true,
                                Items = s.Select(s => s.Property).Select(s => new InfoViewItem()
                                {
                                    Title = s.Meta().DisplayName,
                                    Data = GetDisplayValue(s, Model, db),
                                    Icon = WebIcon.FromString(s.Meta().Icon)
                                }).ToList()
                            }));
                            _sections = _sections.OrderBy(o => groups.IndexOf(o.Name)).Where(w => w.Name != "Misc.")
                                .ToList();
                            if (GeneratorHook != null)
                            {
                                GeneratorHook(Model, _sections);
                            }

                            return _sections;
                        }
                    }
                }

                var ret = new List<InfoViewSection>();
                if (GeneratorHook != null)
                {
                    GeneratorHook(Model, ret);
                }

                return ret;

            }
            catch
            {
                return new List<InfoViewSection>();
            }
        }

        public Dictionary<string, List<ListItem>> CachedLists = new Dictionary<string, List<ListItem>>();

        public string GetDisplayValue(PropertyInfo prop, object model, BaseDB db)
        {
            try
            {
                if (prop.PropertyType.IsEnum)
                {
                    return prop.GetGetMethod().Invoke(model, null)?.ToString().AddSpaces();
                }
                if (prop.IsDictionary())
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        var vall = val as DictionaryItem;
                        if (vall != null)
                        {
                            return "<i style='width:15px;' class='" + vall.Icon + "'></i> " + vall.Name;
                        }
                        return "...";
                    }
                }
                if (prop.IsMultiSelect())
                {
                    var val = prop.GetValue(model);
                    if (val != null && model is BaseEntity)
                    {
                        try
                        {
                            List<ListItem> items = new List<ListItem>();
                            if (CachedLists.ContainsKey(prop.Name))
                            {
                                items = CachedLists[prop.Name];
                            }
                            else
                            {
                                CachedLists[prop.Name] = (model as BaseEntity).GetBaseEntityLogic().GetDropdownDataSource(Session, model as BaseEntity, prop.Name);
                            }

                            if (items.Any())
                            {
                                return String.Join(" ", items.Where(w => val.ToString().Contains(w.Value?.ToString())).Select(s => "<span class='badge badge-sm badge-primary'>" + s.Title + "</span>"));
                            }
                        }
                        catch { }
                    }
                    return "...";
                }
                if (prop.IsPercent())
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        return "<span style='width:25%;'><div style='background-color: #343a40b5;' class='progress'><div class='progress-bar' role='progressbar' style='width: " + val.ToString() + "%; height: 16px;' aria-valuenow='" + val.ToString() + "' aria-valuemin='0' aria-valuemax='100'><strong style='font-size: 10px;margin-left: 3px;'>" + val.ToString() + "%</strong></div></div></span>";
                    }
                }
                if (prop.IsCurrency())
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        return "" + Settings.Current().Platform.Currency + "" + val.ToViewString();
                    }
                }
                if (prop.PropertyType == typeof(TimeSpan) || prop.PropertyType == typeof(TimeSpan?))
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        return ((TimeSpan)val).ToReadableTimespan();
                    }
                }
                if(prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        var b = (bool)val;
                        if (b) { return "<i class='text-success fas fa-check-circle'></i>"; } else { return "<i class='text-danger fas fa-times-circle'></i>"; }
                    }
                    return "<i class='text-danger fas fa-times-circle'></i>";
                }
                if (prop.IsTags())
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        var vals = val.ToString().Split(new string[] { ","}, StringSplitOptions.RemoveEmptyEntries);
                        var ret = "";
                        foreach(var v in vals)
                        {
                            ret += "<span class='badge badge-primary'>" + v + "</span> ";
                        }
                        return ret;
                    }
                }
                if (prop.IsDate())
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        return ((DateTime)val).ToString("dd/MM/yyyy");
                    }
                }
                if (prop.IsTime())
                {
                    var val = prop.GetValue(model);
                    if (val != null)
                    {
                        return ((DateTime)val).ToString("HH:mm");
                    }
                }
                if (prop.IsDropDown() && model is BaseEntity)
                {
                    List<ListItem> items = new List<ListItem>();
                    if(CachedLists.ContainsKey(prop.Name))
                    {
                        items = CachedLists[prop.Name];
                    }
                    else
                    {
                        CachedLists[prop.Name] = (model as BaseEntity).GetBaseEntityLogic().GetDropdownDataSource(Session, model as BaseEntity, prop.Name);
                    }
                    var val = prop.GetValue(model);
                    var item = items.FirstOrDefault(f => f.Value.Equals(val));
                    if (item != null) { return item.Title; }
                    return "...";
                }
                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                {
                    
                    if (prop.GetValue(model) == null)
                    {
                        if(model is BaseEntity)
                        {
                            try
                            {
                                var slogic = (model as BaseEntity).GetBaseEntityLogic();
                                var mob = db.Entry(slogic.GetModel(db,Session, (model as BaseEntity).Id.ToString())).Navigation(prop.Name).Query().FirstOrDefault();
                                if (mob != null)
                                {
                                    var logic = new EntityLogic((mob as BaseEntity), Session);
                                    return "<a class=\"text-primary\" href='" + logic.Url + "'>"  + mob.ToString() + "</a>";
                                }

                            }
                            catch
                            {
                                
                            }
                        }
                        else if( model is DBUser)
                        {
                            var mob = db.Entry(db.SafeUsers.SingleOrDefault(s => s.Id == (model as DBUser).Id)).Navigation(prop.Name).Query().FirstOrDefault();
                            if (mob != null)
                            {
                                var user = mob as DBUser;
                                return "<a class=\"text-primary\" href='" + user.Logic().ProfileUrl(Session,user) + "'>" + mob.ToString() + "</a>";
                            }
                        }
                    }
                    else
                    {
                        var val = prop.GetValue(model);
                        if(val != null && val is BaseEntity)
                        {
                            try
                            {
                                var logic = new EntityLogic((val as BaseEntity), Session);
                                return "<a class=\"text-primary\" href='" + logic.Url + "'>" + val.ToString() + "</a>";

                            }
                            catch
                            {
                                
                            }
                        }
                    }
                }
                if (prop.PropertyType.Name.Contains("List"))
                {
                    if (model is BaseEntity)
                    {
                        if (prop.GetValue(model) == null)
                        {
                            return db.Entry(model).Collection(prop.Name).Query().Count().ToString();
                        }
                    }
                    if (model is DBUser)
                    {
                        if (prop.GetValue(model) == null)
                        {
                            return db.Entry(model).Collection(prop.Name).Query().Count().ToString();
                        }
                    }
                    var val = prop.GetValue(model) as IEnumerable;
                    return val.ToDynamicList().Count.ToString();
                }
                return prop.GetGetMethod().Invoke(model, null)?.ToViewString();
    
            }
            catch(Exception e)
            {
                return e.Message;
            }
        }
    }

    public class InfoViewSection
    {
        public string Name { get; set; }
        public WebIcon Icon { get; set; }
        public string Color { get; set; }
        public SectionType Type { get; set; }
        public bool Wide { get; set; }

        public List<InfoViewItem> Items { get; set; } = new List<InfoViewItem>();

        public enum SectionType
        {
            KeyValue,
            KeyAboveValue,
            Chart,
            LargeText,
            Html,
            Map
        }
    }

    public class InfoViewItem
    {
        public string Title { get; set; }
        public string Data { get; set; }
        public WebIcon Icon { get; set; }
    }

}
