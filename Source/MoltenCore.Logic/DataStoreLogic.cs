using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System.DataStore;
using Syncfusion.DocIO.DLS;
using Syncfusion.OfficeChart.Implementation;
using Syncfusion.XlsIO.Parser.Biff_Records.Formula;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Text;
using MoltenCore.Constants;
using Newtonsoft.Json;

namespace MoltenCore.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using MoltenCore.Data.SQL.Entities.System.DataStore;

    public static class DataStoreValueBuilder
    {
        public static List<DataStoreValue> FromObject(object model)
        {
            var result = new List<DataStoreValue>();

            if (model == null) return result;

            var props = model.GetType()
                             .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                             .Where(p => IsFlatType(p.PropertyType));

            foreach (var prop in props)
            {
                var value = prop.GetValue(model);
                var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                var dsv = new DataStoreValue
                {
                    Name = prop.Name,
                    Type = GetDataStoreValueType(type)
                };

                // Set value based on type
                switch (dsv.Type)
                {
                    case DataStoreValue.Types.String:
                        dsv.StringVal = value?.ToString();
                        break;
                    case DataStoreValue.Types.Int:
                        dsv.IntVal = Convert.ToInt32(value);
                        break;
                    case DataStoreValue.Types.Long:
                        dsv.LongVal = Convert.ToInt64(value);
                        break;
                    case DataStoreValue.Types.Bool:
                        dsv.BoolVal = Convert.ToBoolean(value);
                        break;
                    case DataStoreValue.Types.Decimal:
                        dsv.DecimalVal = Convert.ToDecimal(value);
                        break;
                    case DataStoreValue.Types.Double:
                        dsv.DoubleVal = Convert.ToDouble(value);
                        break;
                    case DataStoreValue.Types.DateTime:
                        dsv.DateTimeVal = Convert.ToDateTime(value);
                        break;
                    case DataStoreValue.Types.TimeSpan:
                        dsv.TimeSpanVal = (TimeSpan)value;
                        break;
                    case DataStoreValue.Types.Json:
                    case DataStoreValue.Types.Object:
                    case DataStoreValue.Types.Array:
                        dsv.JsonVal = Newtonsoft.Json.JsonConvert.SerializeObject(value);
                        break;
                }

                result.Add(dsv);
            }

            return result;
        }

        private static bool IsFlatType(Type type)
        {
            var underlying = Nullable.GetUnderlyingType(type) ?? type;

            return
                underlying.IsPrimitive ||
                underlying == typeof(string) ||
                underlying == typeof(decimal) ||
                underlying == typeof(DateTime) ||
                underlying == typeof(Guid) ||
                underlying == typeof(double) ||
                underlying == typeof(float) ||
                underlying == typeof(int) ||
                underlying == typeof(long) ||
                underlying == typeof(bool) ||
                underlying == typeof(TimeSpan) ||
                underlying.IsEnum;
        }

        private static DataStoreValue.Types GetDataStoreValueType(Type type)
        {
            var t = Nullable.GetUnderlyingType(type) ?? type;

            if (t == typeof(string) || t == typeof(Guid))
                return DataStoreValue.Types.String;
            if (t == typeof(int))
                return DataStoreValue.Types.Int;
            if (t == typeof(long))
                return DataStoreValue.Types.Long;
            if (t == typeof(bool))
                return DataStoreValue.Types.Bool;
            if (t == typeof(decimal))
                return DataStoreValue.Types.Decimal;
            if (t == typeof(double) || t == typeof(float))
                return DataStoreValue.Types.Double;
            if (t == typeof(DateTime))
                return DataStoreValue.Types.DateTime;
            if (t == typeof(TimeSpan))
                return DataStoreValue.Types.TimeSpan;
            if (t.IsEnum)
                return DataStoreValue.Types.String;

            return DataStoreValue.Types.Json;
        }

        public static string FlattenDataStoreValues(List<DataStoreValue> values, string separator = ", ")
        {
            var parts = new List<string>();

            foreach (var val in values)
            {
                string displayValue = val.Type switch
                {
                    DataStoreValue.Types.String => val.StringVal,
                    DataStoreValue.Types.Bool => val.BoolVal.ToString(),
                    DataStoreValue.Types.Decimal => val.DecimalVal.ToString(),
                    DataStoreValue.Types.DateTime => val.DateTimeVal.ToString("yyyy-MM-dd HH:mm"),
                    DataStoreValue.Types.Long => val.LongVal.ToString(),
                    DataStoreValue.Types.Int => val.IntVal.ToString(),
                    DataStoreValue.Types.Double => val.DoubleVal.ToString(),
                    DataStoreValue.Types.Json => "[JSON]",
                    _ => val.StringVal ?? "[Unknown]"
                };

                parts.Add($"{val.Name}: {displayValue}");
            }

            return string.Join(separator, parts);
        }

    }

    public static class DataStoreExtensions 
    {
        public static T GetFromDataStore<T>(this BaseEntity entity, string name, ISessionService session, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            var logic = new DataStoreLogic(session);
            return logic.Get<T>(entity, name, group, db);
        }

        public static List<T> GetAllFromDataStore<T>(this BaseEntity entity,  ISessionService session, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            var logic = new DataStoreLogic(session);
            return logic.GetAll<T>(entity,  group, db);
        }

        public static void SaveToDataDataStore<T>(this BaseEntity entity, T model,  string name, ISessionService session, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            var logic = new DataStoreLogic(session);
            logic.Save<T>( name, model,entity,group, db);
        }
    }
    public class DataStoreLogic : BaseLogic
    {
        private static readonly Type[] Types = new Type[] { typeof(int), typeof(long), typeof(decimal), typeof(double), typeof(DateTime), typeof(TimeSpan), typeof(string), typeof(bool), typeof(MoltenCore.Data.SQL.Entities.Owned.GeoLocation) };
        public DataStoreLogic(ISessionService session) : base(session.CurrentUser, session)
        {
        }

        public T GetWithId<T>(Guid id, BaseDB db = null)
        {
            if(db == null)
            {
                db = Data;
            }
            var item = db.Set<DataStoreEntity>().Single(s => s.Id == id);
            if(item.DataStoreValue == null)
            {
                var ret = ParseToObject<T>(item);
                item.DataStoreValue = JsonConvert.SerializeObject(ret);
                db.PushChanges();
                return ret;
            }
            else
            {
                return JsonConvert.DeserializeObject<T>(item.DataStoreValue);
            }
        }

        //Get all items for user
        public List<T> GetAll<T>(string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            if (db == null) { db = Data; }
            var ret = new List<T>();
            var type = typeof(T).FullName;
            var data = db.Set<DataStoreEntity>().Include(w => w.Values).Include(s => s.Children).Include(w => w.Parent).Where(w => w.AssemblyQualifiedType.Contains(type) && w.Group == group && w.AttachedType == "System" && w.AttachedId == null).ToList();
            foreach (var item in data)
            {
                if(item.DataStoreValue == null)
                {
                    var old = ParseToObject<T>(item);
                    item.DataStoreValue = JsonConvert.SerializeObject(old, Formatting.Indented);
                    db.PushChanges();
                    ret.Add(old);
                }
                else
                {
                    ret.Add(JsonConvert.DeserializeObject<T>(item.DataStoreValue));
                }
            }
            return ret;
        }


        //Get single item for user
        public T Get<T>(string name, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            try
            {
                if (db == null) { db = Data; }
                var ret = new List<T>();
                var type = typeof(T).FullName;
                var data = db.Set<DataStoreEntity>().Include(w => w.Values).Include(s => s.Children).Include(w => w.Parent).SingleOrDefault(w => w.Name == name && w.AssemblyQualifiedType.Contains(type) && w.Group == group && w.AttachedType == "System" && w.AttachedId == null);
                if(data.DataStoreValue == null)
                {
                    var r = ParseToObject<T>(data);
                    data.DataStoreValue = JsonConvert.SerializeObject(r, Formatting.Indented);
                    db.PushChanges();
                    return r;
                }
                else
                {
                    return JsonConvert.DeserializeObject<T>(data.DataStoreValue);
                }
            }
            catch
            {
                return default(T);
            }
        }

        //Save or update item for user
        public void Save<T>(string name, T model, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            if (db == null) { db = Data; }
           // var props = typeof(T).GetProperties().Where(w => Types.Contains(w.PropertyType) || w.PropertyType.IsEnum || typeof(IDataStoreEntity).IsAssignableFrom(w.PropertyType) || w.PropertyType.Name.Contains("List"));
            var entity = db.Set<DataStoreEntity>().Include(s => s.Values).SingleOrDefault(s => s.AttachedId == null && s.AttachedType == "System" && s.Name == name && s.Group == group);
            if (entity == null)
            {
                entity = new DataStoreEntity() {  Tenant = Session.CurrentTenant ,AssemblyQualifiedType = typeof(T).FullName, AttachedId = null, AttachedType = "System", Group = group, Name = name, Values = new List<DataStoreValue>() };
                db.Set<DataStoreEntity>().Add(entity);
            }
            entity.DataStoreValue = JsonConvert.SerializeObject(model, Formatting.Indented);
            Session.SaveChanges();
        }

        //Get all items for user
        public List<T> GetAll<T>(DBUser user, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            if (db == null) { db = Data; }
            var ret = new List<T>();
            var type = typeof(T).FullName;
            var etype = user.GetType().Name;
            var data = db.Set<DataStoreEntity>().Include(w => w.Values).Include(s => s.Children).Include(w => w.Parent).Where(w => w.AssemblyQualifiedType.Contains(type) && w.Group == group && w.AttachedType == etype && w.AttachedId == user.Id).ToList();
            foreach (var item in data)
            {
                if (item.DataStoreValue == null)
                {
                    var old = ParseToObject<T>(item);
                    item.DataStoreValue = JsonConvert.SerializeObject(old, Formatting.Indented);
                    db.PushChanges();
                    ret.Add(old);
                }
                else
                {
                    ret.Add(JsonConvert.DeserializeObject<T>(item.DataStoreValue));
                }
            }
            return ret;
        }


        //Get single item for user
        public T Get<T>(DBUser user, string name, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            try
            {
                if (db == null) { db = Session.Data; }
                var ret = new List<T>();
                var type = typeof(T).FullName;
                var etype = user.GetType().Name;
                var data = db.Set<DataStoreEntity>().Include(w => w.Values).Include(s => s.Children).Include(w => w.Parent).SingleOrDefault(w => w.Name == name && w.AssemblyQualifiedType.Contains(type) && w.Group == group && w.AttachedType == etype && w.AttachedId == user.Id);
                if (data.DataStoreValue == null)
                {
                    var r = ParseToObject<T>(data);
                    data.DataStoreValue = JsonConvert.SerializeObject(r, Formatting.Indented);
                    db.PushChanges();
                    return r;
                }
                else
                {
                    return JsonConvert.DeserializeObject<T>(data.DataStoreValue);
                }
            }
            catch
            {
                return default(T);
            }
        }

        //Save or update item for user
        public void Save<T>(string name, T model, DBUser user, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            try
            {
                if (db == null) { db = Data; }
               // var props = typeof(T).GetProperties().Where(w => Types.Contains(w.PropertyType) || w.PropertyType.IsEnum || typeof(IDataStoreEntity).IsAssignableFrom(w.PropertyType) || w.PropertyType.Name.Contains("List"));
                if (db == null) { db = Session.Data; }
                var aet = user.GetType().Name;
                var entity = db.Set<DataStoreEntity>().Include(s => s.Values).FirstOrDefault(s => s.AttachedId == user.Id && s.AttachedType == aet && s.Name == name && s.Group == group);
                if (entity == null)
                {
                    entity = new DataStoreEntity() { Tenant = user.Tenant, AssemblyQualifiedType = typeof(T).FullName, AttachedId = user.Id, AttachedType = user.GetType().Name, Group = group, Name = name, Values = new List<DataStoreValue>() };
                    db.Set<DataStoreEntity>().Add(entity);
                }
                entity.DataStoreValue = JsonConvert.SerializeObject(model, Formatting.Indented);
                db.PushChanges();
            }
            catch(Exception e)
            {

            }
        }

        //Get all items for entity
        public List<T> GetAll<T>(BaseEntity entity, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            if (db == null) { db = Data; }
            var ret = new List<T>();
            var type = typeof(T).FullName;
            var etype = entity.GetType().Name;
            var eid = entity.Id.ToString();
            var data = db.Set<DataStoreEntity>().Include(w => w.Values).Include(s => s.Children).Include(w => w.Parent).Where(w => w.AssemblyQualifiedType.Contains(type) && w.Group == group && w.AttachedType == etype && w.AttachedId == eid).ToList();
            foreach (var item in data)
            {
                if (item.DataStoreValue == null)
                {
                    var old = ParseToObject<T>(item);
                    item.DataStoreValue = JsonConvert.SerializeObject(old, Formatting.Indented);
                    db.PushChanges();
                    ret.Add(old);
                }
                else
                {
                    ret.Add(JsonConvert.DeserializeObject<T>(item.DataStoreValue));
                }
            }
            return ret;
        }

        //Delete all items for entity
        public bool DeleteAll<T>(BaseEntity entity, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            if (db == null) { db = Data; }
            var ret = new List<T>();
            var type = typeof(T).FullName;
            var etype = entity.GetType().Name;
            var eid = entity.Id.ToString();
            var data = db.Set<DataStoreEntity>().Include(w => w.Values).Include(s => s.Children).Include(w => w.Parent).Where(w => w.AssemblyQualifiedType.Contains(type) && w.Group == group && w.AttachedType == etype && w.AttachedId == eid).ToList();
            foreach (var item in data)
            {
                db.Remove(item);
            }
            db.PushChanges();
            return true;
        }


        //Get single item for entity
        public T Get<T>(BaseEntity entity, string name, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            try
            {
                if (db == null) { db = Data; }
                //var ret = new List<T>();
                var type = typeof(T).FullName;
                var etype = entity.GetType().Name;
                var eid = entity.Id.ToString();
                var data = db.Set<DataStoreEntity>().IgnoreQueryFilters().Include(w => w.Values).IgnoreQueryFilters().Include(s => s.Children).ThenInclude(s => s.Children).IgnoreQueryFilters().Include(w => w.Parent).SingleOrDefault(w => w.Name == name && w.AssemblyQualifiedType.Contains(type) && w.Group == group && w.AttachedType == etype && w.AttachedId == eid);
                if (data?.DataStoreValue == null)
                {
                    var ret = ParseToObject<T>(data);
                    data.DataStoreValue = JsonConvert.SerializeObject(ret);
                    db.PushChanges();
                    return ret;
                }
                else
                {
                    return JsonConvert.DeserializeObject<T>(data.DataStoreValue);
                }
            }
            catch(Exception e)
            {
                return default(T);
            }
        }

        public object Get(Type type, BaseEntity entity, string name, string group = null, BaseDB db = null)
        {
            return typeof(DataStoreLogic).GetMethods().Where(w => w.Name == "Get" && w.IsGenericMethod && w.GetParameters().Length == 3 && w.GetParameters()[0].ParameterType == typeof(BaseEntity) && w.GetParameters()[1].ParameterType == typeof(string)).First().MakeGenericMethod(type).Invoke(this, new object[] { entity, name, group , db});
        }

        //Save or update item for entity
        public void Save<T>(string name, T model, BaseEntity attached, string group = null, BaseDB db = null) where T : IDataStoreEntity
        {
            try
            {
                if (db == null) { db = Session.Data; }
                //var props = typeof(T).GetProperties().Where(w => Types.Contains(w.PropertyType) || w.PropertyType.IsEnum || typeof(IDataStoreEntity).IsAssignableFrom(w.PropertyType) || w.PropertyType.Name.Contains("List"));

                var aid = attached.Id.ToString();
                var aet = attached.GetType().Name;
                var entity = db.Set<DataStoreEntity>().IgnoreQueryFilters().Include(s => s.Values).SingleOrDefault(s => s.AttachedId == aid && s.AttachedType == aet && s.Name == name && s.Group == group);
                if(entity == null)
                {
                    entity = new DataStoreEntity() { Tenant = attached.Tenant, AssemblyQualifiedType = typeof(T).FullName,  AttachedId = attached.Id.ToString(), AttachedType = attached.GetType().Name, Group = group, Name = name , Values = new List<DataStoreValue>()};
                    db.Set<DataStoreEntity>().Add(entity);
                }
                entity.DataStoreValue = JsonConvert.SerializeObject(model, Formatting.Indented);
                Session.SaveChanges();
            }
            catch(Exception e)
            {
                throw (e);
            }
        }

        public void Save(string name, object model, BaseEntity attached, string group = null, BaseDB db = null)
        {
            try
            {
                var type = model.GetType();
                typeof(DataStoreLogic).GetMethods().Where(w => w.Name == "Save" && w.IsGenericMethod && w.GetParameters().Length == 5 && w.GetParameters()[0].ParameterType == typeof(string) && w.GetParameters()[2].ParameterType == typeof(BaseEntity)).First().MakeGenericMethod(type).Invoke(this, new object[] { name, model, attached, group , db});
            }
            catch (Exception e)
            {
                var x = "";
            }
        }       
       
        public static T ParseToObject<T>(DataStoreEntity entity)
        {
            if (entity == null) { return default(T); }
            var instance = Activator.CreateInstance(typeof(T));
            var idprop = instance.GetType().GetProperty("Id");
            if (idprop != null && idprop.PropertyType == typeof(Guid))
            {
                idprop.SetValue(instance, entity.Id);
            }
            if (idprop != null && idprop.PropertyType == typeof(string))
            {
                idprop.SetValue(instance, entity.Id.ToString());
            }
            foreach (var prop in entity.Values)
            {
                BindObject(prop, instance);
            }
            return (T)instance;
        }

        public static void BindObject<T>(DataStoreValue prop, T instance)
        {
            var idprop = instance.GetType().GetProperty("Id");
            if (idprop != null && idprop.PropertyType == typeof(Guid))
            {
                //idprop.SetValue(instance, prop.Id);
            }
            switch (prop.Type)
            {
                case DataStoreValue.Types.Enum:
                    BindValueToObject(instance, prop.StringVal, prop.Name);
                    break;
                case DataStoreValue.Types.String:
                    BindValueToObject(instance, prop.StringVal, prop.Name);
                    break;
                case DataStoreValue.Types.Bool:
                    BindValueToObject(instance, prop.BoolVal, prop.Name);
                    break;
                case DataStoreValue.Types.Decimal:
                    BindValueToObject(instance, prop.DecimalVal, prop.Name);
                    break;
                case DataStoreValue.Types.Double:
                    BindValueToObject(instance, prop.DoubleVal, prop.Name);
                    break;
                case DataStoreValue.Types.DateTime:
                    BindValueToObject(instance, prop.DateTimeVal, prop.Name);
                    break;
                case DataStoreValue.Types.Long:
                    BindValueToObject(instance, prop.LongVal, prop.Name);
                    break;
                case DataStoreValue.Types.Object:
                    BindValueObjectToObject<T>(prop, instance, prop.Name);
                    break;
                case DataStoreValue.Types.Array:
                    BindValueArrayToObject<T>(prop, instance, prop.Name);
                    break;
                case DataStoreValue.Types.Int:
                    BindValueToObject(instance, prop.IntVal, prop.Name);
                    break;
                case DataStoreValue.Types.TimeSpan:
                    BindValueToObject(instance, prop.TimeSpanVal, prop.Name);
                    break;
            }
        }

        private static void BindValueArrayToObject<T>(DataStoreValue value, object instance, string name)
        {
            var arrayItems = value.Values.Where(w => w.Name == name);
            var arrayProp = instance.GetType().GetProperty(name);
            var arrayType = arrayProp.PropertyType.GetGenericArguments().First();
            var arrayInstance = Activator.CreateInstance(arrayProp.PropertyType);
            var arrayAddMethod = arrayInstance.GetType().GetMethod("Add");
            arrayProp.SetValue(instance, arrayInstance);

            foreach (var item in arrayItems)
            {
                var itemInstance = Activator.CreateInstance(Type.GetType(item.AssemblyType));
                arrayAddMethod.Invoke(arrayInstance, new object[] { itemInstance });
                foreach (var prop in item.Values)
                {
                    var bindMethod = typeof(DataStoreLogic).GetMethod("BindObject").MakeGenericMethod(arrayType);
                    bindMethod.Invoke(null, new object[] { prop, itemInstance});
                }
            }
        }

        private static void BindValueObjectToObject<T>(DataStoreValue value, object parentInstance, string name)
        {
            var prop = parentInstance.GetType().GetProperty(name);
            var type = prop.PropertyType;
            var instance = Activator.CreateInstance(type);
            prop.SetValue(parentInstance, instance);
            var data = BaseDB.Create();
            foreach (var subProp in data.Set < DataStoreValue>().IgnoreQueryFilters().Where(w => w.Parent.Id == value.Id).ToList())
            {
                var bindMethod = typeof(DataStoreLogic).GetMethod("BindObject").MakeGenericMethod(type);
                bindMethod.Invoke(null, new object[] { subProp, instance });
            }
        }

        public static void BindValueToObject(object instance, object value, string name)
        {
            var prop = instance.GetType().GetProperty(name);
            if (prop == null) { return; }
            if(value != null)
            {
                if (prop != null && prop.PropertyType.IsAssignableFrom(value.GetType()))
                {
                    prop.SetValue(instance, value);
                }
                if(prop.PropertyType.IsEnum)
                {
                    var newVal = Enum.Parse(prop.PropertyType, (string)value);
                    prop.SetValue(instance, newVal);
                }
            }
            else
            {
                prop.SetValue(instance, value);
            }
        }
    }
}
