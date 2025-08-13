using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Utility;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public static class DynamicQueries
    {
        private static List<Type> Types = new List<Type>() {
            typeof(string),
              typeof(DateTime),
              typeof(DateTime?),
                typeof(int),
                     typeof(int?),
                  typeof(decimal),
                  typeof(decimal?),
                            typeof(double),
                  typeof(double?),
                            typeof(float),
                  typeof(float?),
                            typeof(long),
                  typeof(long?),
                  typeof(DBUser),
                   typeof(bool),
                    typeof(bool?),
                    typeof(Guid),
                    typeof(Guid?),
        };

        public static List<PropertyInfo> SortableFields(Type type)
        {
            var ret = new List<PropertyInfo>();
            var props = type.GetProperties();
            foreach (var prop in props)
            {
                if (prop.IsIndexable())
                {
                    ret.Add(prop);
                }
                if (prop.Meta().AllowSorting)
                {
                    ret.Add(prop);
                }
                else if (prop.Name == "Id")
                {
                    ret.Add(prop);
                }
                else if (prop.Name == "Ref")
                {
                    ret.Add(prop);
                }
                else if (prop.Name == "Key")
                {
                    ret.Add(prop);
                }
                else if (prop.Name == "Created")
                {
                    ret.Add(prop);
                }
            }
            return ret;
        }

        public static IQueryable<object> Search<T>(string query, IQueryable<T> data, IEnumerable<string> fields = null, Type type = null)
        {
            Trace.WriteLine("Generating dyanmic search query -  of " + type.Name);
            if (query == null || query.Length == 0) { return data.Cast<object>(); }
            var props = new List<PropertyInfo>();
            if (type == null) { type = data.FirstOrDefault()?.GetType(); }
            if (type == null) { return data.Cast<object>(); }
            if(fields == null)
            {
                props.AddRange(type.GetProperties().Where(w => w.Name == "Key"));
                props.AddRange(type.GetProperties().Where(w => w.CanWrite && w.GetCustomAttributes(typeof(NotMappedAttribute), false).Count() == 0 && (Types.Contains(w.PropertyType) || w.PropertyType.IsEnum || typeof(BaseEntity).IsAssignableFrom(w.PropertyType))));
                if(type.Name.ToLower().Contains("anonymoustype"))
                {
                    props.AddRange(type.GetProperties().Where(w => (Types.Contains(w.PropertyType) || w.PropertyType.IsEnum || typeof(BaseEntity).IsAssignableFrom(w.PropertyType))));
                }
                Trace.WriteLine("Found  " + props.Count + " properties which are compatible with text search");
                props = props.Where(w => w.Meta().ListingSearch == true).ToList();
            }
            else
            {
                props.AddRange(type.GetProperties().Where(w => fields.Contains(w.Name)));
                Trace.WriteLine("Received  " + props.Count + " properties to use with text search");
            }
            Trace.WriteLine("Generating search for  " + props.Count + " properties");
            if (props.Count == 0) { return data.Cast<object>(); }

            var selectors = new List<string>();

            foreach(var prop in props)
            {
                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                {
                    selectors.Add(EntitySearchSelector(prop, query));
                }
                if (prop.PropertyType == typeof(string))
                {
                    selectors.Add(StringSearchSelector(prop, query));
                }
                if (prop.PropertyType == typeof(DBUser))
                {
                    selectors.Add(UserSearchSelector(prop, query));
                }
                if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                {
                    selectors.Add(IntSearchSelector(prop, query));
                }

                if (prop.PropertyType == typeof(double) || prop.PropertyType == typeof(double?))
                {
                    selectors.Add(DoubleSearchSelector(prop, query));
                }
                if (prop.PropertyType == typeof(float) || prop.PropertyType == typeof(float?))
                {
                    selectors.Add(FloatSearchSelector(prop, query));
                }
                if (prop.PropertyType == typeof(long) || prop.PropertyType == typeof(long?))
                {
                    selectors.Add(LongSearchSelector(prop, query));
                }

                if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                {
                    selectors.Add(DecimalSearchSelector(prop, query));
                }
                if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                {
                    selectors.Add(DateSearchSelector(prop, query));
                }
                if (prop.PropertyType == typeof(Guid) || prop.PropertyType == typeof(Guid?))
                {
                    selectors.Add(GuidSearchSelector(prop, query));
                }
                if (prop.PropertyType.IsEnum)
                {
                    selectors.Add(EnumSearchSelector(prop, query));
                }
            }

            selectors = selectors.Where(w => w != null).Select(s => " ("+s +") ").ToList();
            var dQuery = String.Join(" or ", selectors);
            return data.CastReflected(type).Where(dQuery, query);
        }

        public static string EntitySearchSelector(PropertyInfo prop, string query)
        {
            var ret = "";
            var entityType = prop.PropertyType;
            var searchfields = entityType.GetProperties().Where(w => w.CanWrite && w.GetCustomAttributes(typeof(NotMappedAttribute), false).Count() == 0 && w.PropertyType == typeof(string)).Where(w => w.Name.ToLower().Contains("title") || w.Name.ToLower().Contains("name") || w.Name.ToLower().Contains("subject") || w.Name.ToLower().Contains("description") || w.Name.ToLower().Contains("Key")).ToList();

            //if (!searchfields.Any()) { return null; }
            foreach(var stringProp in searchfields)
            {
                if(Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
                {
                    ret += prop.Name + "." + stringProp.Name + ".Contains(@0) Or " + prop.Name + "." + stringProp.Name + " == @0 Or ";
                }
                else
                {
                    ret += prop.Name + "." + stringProp.Name + ".Contains(@0, \"InvariantCultureIgnoreCase\") Or " + prop.Name + "." + stringProp.Name + " == @0 Or ";
                }
                
            }

            if (Guid.TryParse(query, out Guid g))
            {
                ret += prop.Name + ".Id == @0 Or ";
            }

            if (ret.Length > 0)
            {
                ret = ret.Substring(0, ret.Length - 4);
            }

            if (ret == "")
            {
                return null;
            }

            return ret;
        }

        public static string StringSearchSelector(PropertyInfo prop, string query)
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL && typeof(BaseEntity).IsAssignableFrom( prop.DeclaringType))
            {
                return prop.Name + ".Contains(@0) Or " + prop.Name + " == @0 ";
            }
            else
            {
                return prop.Name + ".Contains(@0, \"InvariantCultureIgnoreCase\") Or " + prop.Name + " == @0 ";
            }
            
        }

        public static string UserSearchSelector(PropertyInfo prop, string query)
        {

            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return prop.Name + ".FirstName.Contains(@0) Or " + prop.Name + ".FirstName == @0 Or " + prop.Name + ".LastName.Contains(@0) Or " + prop.Name + ".LastName == @0";
            }
            else
            {
                return prop.Name + ".FirstName.Contains(@0, \"InvariantCultureIgnoreCase\") Or " + prop.Name + ".FirstName == @0 Or " + prop.Name + ".LastName.Contains(@0, \"InvariantCultureIgnoreCase\") Or " + prop.Name + ".LastName == @0";
            }
            
        }

        public static string DateSearchSelector(PropertyInfo prop, string query)
        {
            DateTime dt = default(DateTime);
            if (DateTime.TryParse(query, out dt))
            {
                var a = dt.Date;
                var b = dt.Date.AddDays(1);
                return prop.Name + " > DateTime(" + a.Year + "," + a.Month + "," + a.Day + ") And " + prop.Name + " <  DateTime(" + b.Year + "," + b.Month + "," + b.Day + ")";
            }
            return null;
        }

        public static string GuidSearchSelector(PropertyInfo prop, string query)
        {
            Guid dt = default(Guid);
            if (Guid.TryParse(query, out dt))
            {
                return prop.Name + " = @0";
            }
            return null;
        }

        public static string IntSearchSelector(PropertyInfo prop, string query)
        {
            int dt = default(int);
            if (int.TryParse(query, out dt))
            {
                return prop.Name + " = " + dt.ToString();
            }
            return null;
        }

        public static string DecimalSearchSelector(PropertyInfo prop, string query)
        {
            decimal dt = default(decimal);
            if (decimal.TryParse(query, out dt))
            {
                return prop.Name + " = " + dt.ToString();
            }
            return null;
        }

        public static string DoubleSearchSelector(PropertyInfo prop, string query)
        {
            double dt = default(double);
            if (double.TryParse(query, out dt))
            {
                return prop.Name + " = " + dt.ToString();
            }
            return null;
        }

        public static string FloatSearchSelector(PropertyInfo prop, string query)
        {
            float dt = default(float);
            if (float.TryParse(query, out dt))
            {
                return prop.Name + " = " + dt.ToString();
            }
            return null;
        }

        public static string LongSearchSelector(PropertyInfo prop, string query)
        {
            long dt = default(long);
            if (long.TryParse(query, out dt))
            {
                return prop.Name + " = " + dt.ToString();
            }
            return null;
        }

        public static string EnumSearchSelector(PropertyInfo prop, string query)
        {
            var names = Enum.GetNames(prop.PropertyType).Where(w => w.ToLower().Contains(query.Replace(" ","").ToLower())).ToList();
            if (!names.Any()) { return null; }
            var ret = "";

            foreach(var match in names)
            {
                ret += prop.Name + " = " + (int)Enum.Parse(prop.PropertyType,match) + " Or ";                
            }

            ret = ret.Substring(0, ret.Length - 4);
            return ret;
        }

        public static List<FilterItem> Filters(Type type, ISessionService session, IEnumerable<string> fields = null)
        {
            if (type == null) { return new List<FilterItem>(); }
            var props = new List<PropertyInfo>();
            if (fields == null)
            {
                props.AddRange(type.GetProperties().Where(w => w.Name == "Key"));
                props.AddRange(type.GetProperties().Where(w => w.CanWrite && w.GetCustomAttributes(typeof(NotMappedAttribute), false).Count() == 0 && (Types.Contains(w.PropertyType) || w.PropertyType.IsEnum || typeof(BaseEntity).IsAssignableFrom(w.PropertyType))));
                props = props.Where(w => w.Meta().AllowFiltering).ToList();
            }
            else
            {
                props.AddRange(type.GetProperties().Where(w => fields.Contains(w.Name)));
            }
            props = props.Where(w => w.HasViewPermissions(session)).ToList();

            if (props.Count == 0) { return new List<FilterItem>(); }
            var ret = new List<FilterItem>();

            foreach (var prop in props.Where(w => w.Name != "Tenant" && w.Name != "AllTenants"))
            {
                if (prop.PropertyType.IsEnum)
                {
                    ret.Add(EnumFilter(session,prop));
                }
                else if (prop.IsDictionary())
                {
                    ret.Add(DictionaryFilter(session, prop));
                }
                else if (prop.IsCurrency())
                {
                    ret.Add(CurrencyFilter(session, prop));
                }
                else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                {
                    ret.Add(DateFilter(session, prop));
                }
                else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                {
                    ret.Add(IntFilter(session, prop));
                }
                else if (prop.PropertyType == typeof(long) || prop.PropertyType == typeof(long?))
                {
                    ret.Add(LongFilter(session, prop));
                }
                else if (prop.PropertyType == typeof(double) || prop.PropertyType == typeof(double?))
                {
                    ret.Add(DoubleFilter(session, prop));
                }
                else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                {
                    ret.Add(DecimalFilter(session, prop));
                }
                else if (prop.PropertyType == typeof(float) || prop.PropertyType == typeof(float?))
                {
                    ret.Add(FloatFilter(session, prop));
                }
                else if (prop.PropertyType == typeof(DBUser))
                {
                    ret.Add(UserFilter(session, prop));
                }
                else if (prop.PropertyType.BaseType == typeof(BaseEntity))
                {
                    ret.Add(EntityFilter(session,prop));
                }
                else if (prop.PropertyType == typeof(bool))
                {
                    ret.Add(BoolFilter(session, prop));
                }
            }
            if(type.Meta().UserTagging)
            {
                ret.Add(TaggedFilter(session,type));
            }
            return ret;
        }

        private static FilterItem TaggedFilter(ISessionService session, Type type)
        {
            var ret = new FilterItem(type.Name)
            {
                PropertyName = "Id",
                Icon = "fad fa-users",
                DisplayNane = "Assignee",
                Type = FilterType.Assignee,
                Options = new List<FilterItem.Option>() { 
                    new FilterItem.Option("Specific User","user", "fad fa-user-check")
                }
            };

            ret.UserOptionsList = UserOptionsList(ret, session);
            return ret;
        }

        private static FilterItem BoolFilter(ISessionService session, PropertyInfo prop)
        {
            var style = prop.BoolStyle();
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Bool,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option(style.True,true.ToString(), WebIcon.Duotone.VoteYea.CssClass),
                    new FilterItem.Option(style.False,false.ToString(), WebIcon.Duotone.VoteNay.CssClass)
                }
            };
        }

        private static FilterItem UserFilter(ISessionService session, PropertyInfo prop)
        {
            var ret = new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon, 
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.User,
                Options = new List<FilterItem.Option>() 
                {
                    new FilterItem.Option("Specific User","User", WebIcon.Duotone.UserCheck.CssClass),
                  //  new FilterItem.Option("Group","Group", WebIcon.Duotone.Users),
                    new FilterItem.Option("Organisation","Organisation", WebIcon.Duotone.UsersCrown.CssClass),
                    new FilterItem.Option("Department","Department", WebIcon.Duotone.UsersClass.CssClass),
                    new FilterItem.Option("Manager","Manager", WebIcon.Duotone.UserTie.CssClass),
                }
            };
            ret.UserOptionsList = UserOptionsList(ret, session);
            return ret;
        }

        public static List<ListItem> UserOptionsList(FilterItem filter, ISessionService session)
        {
            if (filter.IsSpecificUser)
            {
                var ret = session.Data.SafeUsers.ToList();
                if (session.CurrentUser.Org != null)
                {
                    ret = ret.Where(w => w.Org?.Id == session.CurrentUser.Org?.Id || w.Org ==  null).ToList();
                }
                return ret.Select(s => new ListItem(s.DisplayName, s)).ToList();;
            }
            if (filter.IsSpecificUserGroup)
            {
                return session.Data.Set<UserGroup>().ToList().Select(s => new ListItem(s.Name, s.Id.ToString())).ToList();
            }
            if (filter.IsSpecificUserOrganisation)
            {
                var ret = session.Data.Set<Organisation>().ToList();
                if (session.CurrentUser.Org != null)
                {
                    ret = ret.Where(w => w.Id == session.CurrentUser.Org?.Id).ToList();
                }
                return ret.Select(s => new ListItem(s.Name, s, "fad fa-sitemap")).ToList();;
            }
            if (filter.IsSpecificUserManager)
            {
                
                var ret = session.Data.SafeUsers.ToList();
                if (session.CurrentUser.Org != null)
                {
                    ret = ret.Where(w => w.Org?.Id == session.CurrentUser.Org?.Id || w.Org ==  null).ToList();
                }
                return ret.Select(s => new ListItem(s.DisplayName, s)).ToList();
            }
            if (filter.IsSpecificUserDepartment)
            {
                return session.Data.Set<DictionaryItem>().Where(w => w.Dictionary.Key == Constants.SystemDictionayKeys.Departments).ToList().Select(s => new ListItem(s.Name, s.Key, s.Icon)).ToList();
            }
            if(filter.Type == FilterType.Assignee)
            {
                var realType = BaseDB.GetDBTypeFromName(filter.ModelType);
                var logic = realType.GetBaseEntityLogic();
                var options = logic.TaggablePeople(session);
                if (session.CurrentUser.Org != null)
                {
                    options = options.Where(w => w.Org?.Id == session.CurrentUser.Org?.Id || w.Org ==  null).ToList();
                }
                return options.Select(s => new ListItem(s.DisplayName, s)).ToList();
            }
            return new List<ListItem>();
        }

        // UPDATE: 18-7-2025 Fix Bug 
        // System.Data.SqlTypes.SqlNullValueException: Data is Null. This method or property cannot be called on Null values.
        // by Nur Cholis
        private static FilterItem EntityFilter(ISessionService session, PropertyInfo prop)
        {
            var options = new List<FilterItem.Option>();
            var type = prop.PropertyType;

            if (typeof(BaseEntity).IsAssignableFrom(type))
            {
                try
                {
                    var dbSetMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)
                                                        .MakeGenericMethod(type);

                    var dbSet = dbSetMethod.Invoke(session.Data, null) as IQueryable<BaseEntity>;

                    if (dbSet != null)
                    {
                        var allEntities = new List<BaseEntity>();

                        try
                        {
                            allEntities = dbSet.ToList();
                            Console.WriteLine($"📦 EntityFilter: Loaded {allEntities.Count} raw entities for type: {type.Name}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ EntityFilter FAILED during materialization for type: {type.Name}");
                            Console.WriteLine($"⛔ SqlNullValueException: {ex.Message}");
                            return new FilterItem(prop.DeclaringType.Name)
                            {
                                PropertyName = prop.Name,
                                Icon = prop.Meta().Icon,
                                DisplayNane = prop.Meta().DisplayName,
                                Type = FilterType.Entity,
                                Options = new List<FilterItem.Option>()
                            };
                        }

                        var filteredEntities = allEntities
                            .Where(e => e != null && e.Tenant != null && e.Tenant.Id == session.CurrentUser.Tenant.Id)
                            .ToList();

                        int skipped = 0;

                        foreach (var e in filteredEntities)
                        {
                            try
                            {
                                if (e.Id == Guid.Empty) { skipped++; continue; }

                                string displayName = "(Unnamed)";
                                string icon = null;

                                // cari properti yang cocok untuk dijadikan nama tampilan
                                var possibleNameProps = new[] { "Name", "ProductName", "Key" };

                                foreach (var propName in possibleNameProps)
                                {
                                    var propInfo = e.GetType().GetProperty(propName);
                                    if (propInfo?.CanRead == true)
                                    {
                                        var value = propInfo.GetValue(e)?.ToString();
                                        if (!string.IsNullOrWhiteSpace(value))
                                        {
                                            displayName = value;
                                            break;
                                        }
                                    }
                                }

                                var iconProp = e.GetType().GetProperty("Icon");
                                if (iconProp?.CanRead == true)
                                    icon = iconProp.GetValue(e)?.ToString();

                                if (string.IsNullOrWhiteSpace(displayName)) { skipped++; continue; }

                                options.Add(new FilterItem.Option()
                                {
                                    Key = displayName,
                                    Value = e.Id.ToString(),
                                    Icon = icon
                                });
                            }
                            catch (Exception innerEx)
                            {
                                skipped++;
                                Console.WriteLine($"⚠️ Skipping entity from {type.Name}: {innerEx.Message}");
                                Console.WriteLine($"   🔍 EntityId: {e?.Id}, Name: {e?.GetType().GetProperty("Name")?.GetValue(e)}");
                                continue;
                            }
                        }

                        Console.WriteLine($"✅ EntityFilter success for type: {type.Name}. Added: {options.Count}, Skipped: {skipped}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ EntityFilter FAILED for type: " + type.Name);
                    Console.WriteLine("⛔ Exception: " + ex.Message);
                    Console.WriteLine("📌 Property: " + prop.Name);
                    return new FilterItem(prop.DeclaringType.Name)
                    {
                        PropertyName = prop.Name,
                        Icon = prop.Meta().Icon,
                        DisplayNane = prop.Meta().DisplayName,
                        Type = FilterType.Entity,
                        Options = new List<FilterItem.Option>()
                    };
                }
            }

            var ret = new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Entity,
                Options = options
            };

            ret.UserOptionsList = UserOptionsList(ret, session);
            return ret;
        }

        private static FilterItem EnumFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Enum,
                Options = Enum.GetNames(prop.PropertyType).OrderBy(o => o).Select(s => new FilterItem.Option(s.ToString().AddSpaces(), Enum.Parse(prop.PropertyType, s).ToString(), Enum.Parse(prop.PropertyType, s).EnumIcon())).ToList()
            };
        }

        private static FilterItem DateFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Date,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option("Specific Date","Day", WebIcon.Duotone.CalendarwithDayFocus.CssClass),
                    new FilterItem.Option("Before Date","Before", WebIcon.Duotone.CalendarMinus.CssClass),
                    new FilterItem.Option("After Date","After", WebIcon.Duotone.CalendarPlus.CssClass),
                    new FilterItem.Option("Between Dates","Between", WebIcon.Duotone.CalendarStar.CssClass),
                }
            };
        }

        private static FilterItem DictionaryFilter(ISessionService session, PropertyInfo prop)
        {
            var dic = prop.DictionaryKey();
            var dicItems = session.Data.Set<DictionaryItem>().Where(w => !w.Members.Any() && (w.Dictionary.Key == dic || w.Group.Dictionary.Key == dic || w.Group.Group.Dictionary.Key == dic || w.Group.Group.Group.Dictionary.Key == dic)).OrderBy(o => o.Name).ToList();
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Dictionary,
                Options = dicItems.Select(s => new FilterItem.Option()
                {
                    Key = s.Name,
                    Value = s.Id.ToString(),
                    Icon = s.Icon
                }).ToList()
            };
        }

        private static FilterItem IntFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Int,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option("Equal to","Equal", WebIcon.Duotone.Equals.CssClass),
                    new FilterItem.Option("More Then","More", WebIcon.Duotone.chevronright.CssClass),
                    new FilterItem.Option("Less Than","Less", WebIcon.Duotone.chevronleft.CssClass),
                    new FilterItem.Option("Between","Between", WebIcon.Duotone.AlternateHorizontalEllipsis.CssClass),
                }
            };
        }

        private static FilterItem DecimalFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Decimal,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option("Equal to","Equal", WebIcon.Duotone.Equals.CssClass),
                    new FilterItem.Option("More Then","More", WebIcon.Duotone.chevronright.CssClass),
                    new FilterItem.Option("Less Than","Less", WebIcon.Duotone.chevronleft.CssClass),
                    new FilterItem.Option("Between","Between", WebIcon.Duotone.AlternateHorizontalEllipsis.CssClass),
                }
            };
        }

        private static FilterItem CurrencyFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Currency,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option("Equal to","Equal", WebIcon.Duotone.Equals.CssClass),
                    new FilterItem.Option("More Then","More", WebIcon.Duotone.chevronright.CssClass),
                    new FilterItem.Option("Less Than","Less", WebIcon.Duotone.chevronleft.CssClass),
                    new FilterItem.Option("Between","Between", WebIcon.Duotone.AlternateHorizontalEllipsis.CssClass),
                }
            };
        }

        private static FilterItem FloatFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Float,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option("Equal to","Equal", WebIcon.Duotone.Equals.CssClass),
                    new FilterItem.Option("More Then","More", WebIcon.Duotone.chevronright.CssClass),
                    new FilterItem.Option("Less Than","Less", WebIcon.Duotone.chevronleft.CssClass),
                    new FilterItem.Option("Between","Between", WebIcon.Duotone.AlternateHorizontalEllipsis.CssClass),
                }
            };
        }

        private static FilterItem DoubleFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Double,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option("Equal to","Equal", WebIcon.Duotone.Equals.CssClass),
                    new FilterItem.Option("More Then","More", WebIcon.Duotone.chevronright.CssClass),
                    new FilterItem.Option("Less Than","Less", WebIcon.Duotone.chevronleft.CssClass),
                    new FilterItem.Option("Between","Between", WebIcon.Duotone.AlternateHorizontalEllipsis.CssClass),
                }
            };
        }

        private static FilterItem LongFilter(ISessionService session, PropertyInfo prop)
        {
            return new FilterItem(prop.DeclaringType.Name)
            {
                PropertyName = prop.Name,
                Icon = prop.Meta().Icon,
                DisplayNane = prop.Meta().DisplayName,
                Type = FilterType.Long,
                Options = new List<FilterItem.Option>()
                {
                    new FilterItem.Option("Equal to","Equal", WebIcon.Duotone.Equals.CssClass),
                    new FilterItem.Option("More Then","More", WebIcon.Duotone.chevronright.CssClass),
                    new FilterItem.Option("Less Than","Less", WebIcon.Duotone.chevronleft.CssClass),
                    new FilterItem.Option("Between","Between", WebIcon.Duotone.AlternateHorizontalEllipsis.CssClass),
                }
            };
        }

        public static IQueryable<object> SortResults<T>(IQueryable<T> data, string property, bool desc, Type type = null)
        {
            if (type == null)
            {
                var first = data.FirstOrDefault();
                if (first == null) { return data.Cast<object>(); }
                type = first.GetType();
            }
            if (desc) { return data.CastReflected(type).OrderBy(property + " descending"); }
            return data.CastReflected(type).OrderBy(property);
        }

        public static IQueryable<T> Filter<T>(ISessionService session, IQueryable<T> data, Type type, params FilterItem[] items)
        {
            return Filter(session, data, items.ToList(), type);
        }

        public static IQueryable<T> Filter<T>(ISessionService session, IQueryable<T> data, params FilterItem[] items)
        {
            return Filter(session, data, items.ToList());
        }

        public static IQueryable<T> Filter<T>(ISessionService session, IQueryable<T> data,  List<FilterItem> items, Type type = null)
        {
            if (!items.Where(w => w.Enabled).Any()) { return data; }
            if(type == null)
            {
                var first = data.FirstOrDefault();
                if (first == null) { return data; }
                type = first.GetType();
            }
            var selectors = new List<string>();
            foreach(var filter in items.Where(w => w.Enabled))
            {
                var property = type.GetProperty(filter.PropertyName);
                if(filter.IsNumberFilter)
                {
                    selectors.Add(NumberFilterSelector(session, property, filter));
                }
                else
                {
                    switch (filter.Type)
                    {
                        case FilterType.Enum:
                            selectors.Add(EnumFilterSelector(session, property, filter));
                            break;
                        case FilterType.Dictionary:
                            selectors.Add(DictionaryFilterSelector(session, property, filter));
                            break;
                        case FilterType.Bool:
                            selectors.Add(BoolFilterSelector(session, property, filter));
                            break;
                        case FilterType.User:
                            selectors.Add(UserFilterSelector(session, property, filter));
                            break;
                        case FilterType.Entity:
                            selectors.Add(EntityFilterSelector(session, property, filter));
                            break;
                        case FilterType.Date:
                            selectors.Add(DateFilterSelector(session, property, filter));
                            break;
                        case FilterType.Assignee:
                            selectors.Add(AssigneeFilterSelector(session, property, filter));
                            break;
                    }
                }
            }
            selectors = selectors.Where(w => w != null&& w != "").ToList();
            var query = String.Join(" AND ", selectors);
            if (query == "") { return data.CastReflected(type).Cast<T>();  }
            return data.CastReflected(type).Where(query).Cast<T>();
        }
        private static string AssigneeFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            var tags = session.Data.Set<TaggedUser>().Where(w => w.ModelType == filter.ModelType && w.UserId == (filter.UserFilter as DBUser).Id).Select(s => s.ModelId).ToList();
            var cc = new List<string>();
            foreach(var tag in tags)
            {
                cc.Add("Id = \"" + tag + "\"");
            }
            if(!tags.Any())
            {
                return "Id = \"" + Guid.NewGuid() + "\"";
            }
            return String.Join(" OR ",cc);
        }
        private static string DateFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            if (filter.IsBeforeDate)
            {
                if(filter.Before.HasValue)
                {
                    return property.Name + " < DateTime(" + filter.Before.Value.Year +  "," + filter.Before.Value.Month + "," + filter.Before.Value.Day + ")";
                }
            }
            if (filter.IsAfterDate)
            {
                if (filter.After.HasValue)
                {
                    return property.Name + " > DateTime(" + filter.After.Value.Year + "," + filter.After.Value.Month + "," + filter.After.Value.Day + ")";
                }
            }
            if (filter.IsSpecificDate)
            {
                if (filter.Date.HasValue)
                {
                    var to = filter.Date.Value.Date.AddDays(1);
                    return property.Name + " > DateTime(" + filter.Date.Value.Year + "," + filter.Date.Value.Month + "," + filter.Date.Value.Day + ") && " + property.Name + " < DateTime(" + to.Year + "," + to.Month + "," + to.Day + ")";
                }
            }
            if (filter.IsDuringDate)
            {
                if (filter.Before.HasValue && filter.After.HasValue)
                {
                    return property.Name + " < DateTime(" + filter.Before.Value.Year + "," + filter.Before.Value.Month + "," + filter.Before.Value.Day + ") AND "+ property.Name + " > DateTime(" + filter.After.Value.Year + "," + filter.After.Value.Month + "," + filter.After.Value.Day + ")";
                }
            }
            return null;
        }

        private static string EntityFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            return property.Name + ".Id = \"" + filter.CurrentSelections.First().Value.ToString() + "\"";
        }

        private static string UserFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            if(filter.UserFilter != null)
            {
                if (filter.IsSpecificUser)
                {
                    var user = filter.UserFilter as DBUser;
                    if(user != null)
                    {
                        return property.Name + ".Id = \"" +user.Id + "\"";
                    }
                }
                if (filter.IsSpecificUserDepartment)
                {
                    return property.Name + ".Department = \"" + filter.UserFilter.ToString() + "\"";
                }
                if (filter.IsSpecificUserGroup)
                {

                }
                if (filter.IsSpecificUserManager)
                {
                    var user = filter.UserFilter as DBUser;
                    if (user != null)
                    {
                        return property.Name + ".Manager.Id = \"" + user.Id + "\"";
                    }
                }
                if (filter.IsSpecificUserOrganisation)
                {
                    return property.Name + ".Org.Id = \"" + filter.UserFilter.GetType().GetProperty("Id").GetValue(filter.UserFilter).ToString() + "\"";
                }
            }
            return null;
        }

        private static string BoolFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            return filter.PropertyName + " = " + filter.CurrentSelections[0].Value;
        }

        private static string DictionaryFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            var dics = "";
            foreach (var en in filter.CurrentSelections)
            {
                var index = filter.CurrentSelections.IndexOf(en);
                var line = filter.PropertyName + ".Id = \"" + en.Value.ToString() + "\"";
                if (index > 0) { line = " OR " + line; }
                dics = dics + line;
            }
            return dics;
        }

        private static string EnumFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            var enums = "";
            var enumType = property.PropertyType;
            foreach (var en in filter.CurrentSelections)
            {
                var index = filter.CurrentSelections.IndexOf(en);
                var line = filter.PropertyName + " = \""+ filter.CurrentSelections[index].Value + "\"";
                if (index > 0) { line = " OR " + line; }
                enums = enums + line;
            }
            return enums;
        }

        private static string NumberFilterSelector(ISessionService session, PropertyInfo property, FilterItem filter)
        {
            if (filter.IsMoreThan)
            {
                var morethan = filter.GetFilterNumberValue(NumberValueType.Morethan);
                if (morethan == null) { return null; }
                return property.Name + " > " + morethan;
            }
            if (filter.IsLessThan)
            {
                var lessthan = filter.GetFilterNumberValue(NumberValueType.LessThen);
                if (lessthan == null) { return null; }
                return property.Name + " < " + lessthan;
            }
            if (filter.IsEqualTo)
            {
                var equalto = filter.GetFilterNumberValue(NumberValueType.EqualTo);
                if (equalto == null) { return null; }
                return property.Name + " = " + equalto;
            }
            if (filter.IsBetween)
            {
                var morethan = filter.GetFilterNumberValue(NumberValueType.Morethan);
                if (morethan == null) { return null; }
                var lessthan = filter.GetFilterNumberValue(NumberValueType.LessThen);
                if (lessthan == null) { return null; }
                return property.Name + " > " + morethan + " AND " + property.Name + " < " + lessthan;
            }
            return null;
        }


    }
}
