using MoltenCore.Constants;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.System.Approval;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace MoltenCore.Logic.Entities
{
    public class ApprovalConditionLogic : BaseEntityLogic<ApprovalCondition>
    {
        public ApprovalConditionLogic(Type type) : base(type) { }

        public override List<ListItem> GetDropdownDataSource(ISessionService session, BaseEntity entity, string property)
        {
            var cond = entity as ApprovalCondition;
            var process = cond._EntityProcess as EntityProcess;
            if(process == null)
            {
                if (cond.Group == null && cond.Ref == 0) { session.Data.Entry(cond).Navigation(nameof(cond.Group)).Load(); }
                cond._EntityProcess = EntityProcess.Processes.First(f => f.EntityType.Name == cond.Group.EntityType);
                process = cond._EntityProcess as EntityProcess;
            }

            if (property == nameof(ApprovalCondition.Property))
            {
                var props = ConditionPropertiesList(session, cond);
                return props;
            }

            if (property == nameof(ApprovalCondition.Type))
            {
                var ret = base.GetDropdownDataSource(session, entity, property);
                var e = ret.First(f => f.Title == "Entity");
                e.Title = process.EntityType.Meta().Name;
                e.Icon = process.EntityType.Meta().Icon;
                return ret;
            }

            if (property == nameof(ApprovalCondition.CustomClass))
            {
                return process.CustomConditionalValues.Select(s => new ListItem(s.Name, s.Name, s.Icon.CssClass)).ToList();
            }

            if (property == nameof(ApprovalCondition.PropertyConditionContextType) && TargetPropertyType(session, cond) == typeof(string))
            {
                var ret = base.GetDropdownDataSource(session, entity, property);
                foreach(var item in ret)
                {
                    if (item.Title == "Is")
                    {
                        item.Title = "Does";
                    }
                    if (item.Title == "Is Not")
                    {
                        item.Title = "Does Not";
                    }
                }
                return ret;
            }
            if (property == nameof(ApprovalCondition.PropertyConditionType) && TargetPropertyType(session, cond) == typeof(string))
            {
                var ret = base.GetDropdownDataSource(session, entity, property);
                ret = ret.Where(w => w.Value != null ).Where(w => w.Value.Equals(PropertyConditionTypes.EndWith) || w.Value.Equals(PropertyConditionTypes.Contain) || w.Value.Equals(PropertyConditionTypes.StartWith) || w.Value.Equals(PropertyConditionTypes.Equal)).ToList();
                return ret;
            }
            if (property == nameof(ApprovalCondition.PropertyConditionType) && TargetPropertyType(session, cond) != typeof(string))
            {
                var ret = base.GetDropdownDataSource(session, entity, property);
                ret = ret.Where(w => w.Value != null).Where(w => !w.Value.Equals(PropertyConditionTypes.EndWith) && !w.Value.Equals(PropertyConditionTypes.Contain) && !w.Value.Equals(PropertyConditionTypes.StartWith) || w.Value.Equals(PropertyConditionTypes.Equal)).ToList();
                return ret;
            }


            if (property == nameof(ApprovalCondition.CustomClass))
            {
                return process.CustomConditionalValues.Select(s => new ListItem(s.Name, s.Name, s.Icon.CssClass)).ToList();
            }

            if (property == nameof(ApprovalCondition.PropertyComparisonListValue))
            {
                if(cond.Type == ApprovalCondition.PropertyClassTypes.Entity || cond.Type == ApprovalCondition.PropertyClassTypes.Creator)
                {
                    var pp = TargetProperty(session, cond);
                    if(pp != null)
                    {
                        if (pp != null && pp.IsEnum())
                        {
                            var t = pp.PropertyType;
                            var names = Enum.GetValues(t).Cast<object>();
                            return names.Select(s => new ListItem(s.ToString().AddSpaces(), s.ToString(), s.EnumIcon())).ToList();
                        }
                        if(pp.IsDictionary())
                        {
                            var key = pp.GetCustomAttribute<CoreDictionary>().Key;
                            var dic = session.Data.Set<Dictionary>().Include(f => f.Members).FirstOrDefault(f => f.Key == key);
                            return dic.Members.Select(s => new ListItem(s.Name, s.Id.ToString(), s.Icon)).ToList();
                        }
                        if (pp.IsBaseEntity())
                        {
                            var type = pp.PropertyType;
                            var models = session.GetModels(type.Name, false).Select(s => new { s.Id, s.Meta.Description }).ToList();
                            return models.Select(s => new ListItem(s.Description, s.Id.ToString())).ToList();
                        }
                        if (pp.PropertyType == typeof(DBUser))
                        {
                            var models = session.Data.SafeUsers.Select(s => new { s.DisplayName, s.Id });
                            return models.Select(s => new ListItem(s.DisplayName, s.Id, null)).ToList();
                        }

                    }
                }
                else if(cond.Type == ApprovalCondition.PropertyClassTypes.CreatorGroup)
                {
                    var groups = session.Data.Set<UserGroup>().Select(s => new { s.Id, s.Meta.Description, s.Icon }).ToList();
                    return groups.Select(s => new ListItem(s.Description, s.Id.ToString(), s.Icon)).ToList();
                }
            }
            return base.GetDropdownDataSource(session, entity, property);
        }

        public override void OnPropertyChanged(ISessionService session, BaseEntity entity, PropertyInfo prop)
        {
            var cond = entity as ApprovalCondition;
            var process = cond._EntityProcess as EntityProcess;
            if (process == null)
            {
                if (cond.Group == null && cond.Ref == 0) { session.Data.Entry(cond).Navigation(nameof(cond.Group)).Load(); }
                cond._EntityProcess = EntityProcess.Processes.First(f => f.EntityType.Name == cond.Group.EntityType);
                process = cond._EntityProcess as EntityProcess;
            }
            if (prop.Name == nameof(ApprovalCondition.Property))
            {
                cond.PropertyTypeName = TargetPropertyTyepFriendlyName(session, cond);
            }
            if (prop.Name == nameof(ApprovalCondition.Type))
            {
                cond.PropertyTypeName = null;
                cond.Property = null;
            }

            base.OnPropertyChanged(session, entity, prop);
        }

        public string ExpressionDescription(ISessionService session, ApprovalCondition cond)
        {
            var propName = cond.Property ?? "??";
            var comparisonValue = GetComparisonValue(session, cond);
            var ooperator = cond.PropertyConditionContextType.ToString().AddSpaces();
            var condition = cond.PropertyConditionType.ToString().AddSpaces();
            return propName + " " + ooperator + " " + condition + " " + comparisonValue.ToString();
        }

        public async Task<bool> EvaluateCondition(ISessionService session, ApprovalCondition cond, BaseEntity entity)
        {
            var ret = false;
            var val = await TargetEvaluationValue(session, cond, entity);
            var comparisonValue = GetComparisonValue(session, cond);

            if(cond.Type == ApprovalCondition.PropertyClassTypes.CreatorGroup)
            {
                if(cond.PropertyConditionContextType == PropertyConditionContextTypes.Is)
                {
                    return ((List<UserGroup>)val).Contains((UserGroup)comparisonValue);
                }
                else
                {
                    return !((List<UserGroup>)val).Contains((UserGroup)comparisonValue);
                }
            }

            if (val != null && comparisonValue != null)
            {
                switch (cond.PropertyConditionType)
                {
                    case PropertyConditionTypes.Equal:
                        ret = val.Equals(comparisonValue);
                        break;
                    case PropertyConditionTypes.GreaterThan:
                        var gt = Expression.GreaterThan(Expression.Constant(val), Expression.Constant(comparisonValue));
                        ret = Expression.Lambda<Func<bool>>(gt).Compile()();
                        break;
                    case PropertyConditionTypes.LessThan:
                        var lt = Expression.LessThan(Expression.Constant(val), Expression.Constant(comparisonValue));
                        ret = Expression.Lambda<Func<bool>>(lt).Compile()();
                        break;
                    case PropertyConditionTypes.Contain:
                        ret = ((string)val).Contains((string)comparisonValue);
                        break;
                    case PropertyConditionTypes.StartWith:
                        ret = ((string)val).StartsWith((string)comparisonValue);
                        break;
                    case PropertyConditionTypes.EndWith:
                        ret = ((string)val).EndsWith((string)comparisonValue);
                        break;
                }
                if (cond.PropertyConditionContextType == PropertyConditionContextTypes.IsNot)
                {
                    ret = !ret;
                }
            }

            return ret;
        }

        public object GetComparisonValue(ISessionService session, ApprovalCondition cond)
        {
 
            try
            {
                var type = TargetPropertyType(session, cond);// TargetProperty(session, cond).PropertyType;
                object value = null;
                if(cond.Type == ApprovalCondition.PropertyClassTypes.CreatorGroup)
                {
                    value = new Guid((string)cond.PropertyComparisonListValue);
                    value = session.Data.Set<UserGroup>().FirstOrDefault(f => f.Id == (Guid)value);
                    return value;
                }
                else if(type.IsEnum)
                {
                    value = cond.PropertyComparisonListValue;
                }
                else if (type == typeof(DBUser))
                {
                    value = session.Data.Users.FirstOrDefault(f => f.Id == cond.PropertyComparisonListValue);
                    return value;
                }
                else if (typeof(BaseEntity).IsAssignableFrom(type))
                {
                    value = session.GetModel(type.Name, new Guid(cond.PropertyComparisonListValue));
                    return value;
                }
                else
                {
                    value = cond.PropertyComparisonValue;
                }

                var t = ((string)value).DetectPotentialTypes(new Type[] { type }.ToList());
                return t.FirstOrDefault(f => f.Type == type)?.Result;
            }
            catch { }
            return null;
        }

        public async Task<object> TargetEvaluationValue(ISessionService session, ApprovalCondition cond, BaseEntity entity)
        {
            var process = cond._EntityProcess as EntityProcess;
            if (process == null)
            {
                if (cond.Group == null && cond.Ref == 0) { session.Data.Entry(cond).Navigation(nameof(cond.Group)).Load(); }
                cond._EntityProcess = EntityProcess.Processes.First(f => f.EntityType.Name == cond.Group.EntityType);
                process = cond._EntityProcess as EntityProcess;
            }

            object target = null;
            switch (cond.Type)
            {
                case ApprovalCondition.PropertyClassTypes.Creator:
                    session.Data.Entry(entity).Navigation(nameof(entity.Creator)).Load();
                    target= entity.Creator;
                    break;
                case ApprovalCondition.PropertyClassTypes.CreatorGroup:
                    return RoleLogic.GroupsForUser(entity.Creator, session);
                case ApprovalCondition.PropertyClassTypes.Entity:
                    target = entity;
                    break;
                case ApprovalCondition.PropertyClassTypes.ComputedValue:
                    var ret = process.CustomConditionalValues.FirstOrDefault(f => f.Name == cond.CustomClass); 
                    return await ret.GetValue.Invoke(session, entity);
            }

            var prop = target.GetType().GetProperty(cond.Property);
            if(target is BaseEntity || target is DBUser)
            {
                if (prop.PropertyType == typeof(DBUser)) { session.Data.Entry(target).Navigation(prop.Name).Load(); }
                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType)) { session.Data.Entry(target).Navigation(prop.Name).Load(); }
            }
            var val = prop.GetValue(target);
            return val;
        }

        public string TargetPropertyTyepFriendlyName(ISessionService session, ApprovalCondition cond)
        {
            var targetProp = TargetPropertyType(session, cond);
            if (targetProp.IsEnum()) { return "Static List"; }
            if (targetProp == typeof(DBUser)) { return "System User"; }
            if (targetProp.IsNumber()) { return "Numeric Value"; }
            if (targetProp == typeof(DateTime) || targetProp == typeof(DateTime?)) { return "Date / Time"; }
            if (targetProp == typeof(DictionaryItem) ){ var key = targetProp.GetCustomAttribute<CoreDictionary>().Key; var dic = session.Data.Set<Dictionary>().FirstOrDefault(f => f.Key == key); return dic?.Name ?? "Dictionary Item"; }
            if (targetProp.IsBaseEntity()) { return targetProp.Meta().Name; }
            if (targetProp == typeof(string)) { return "Text"; }
            return "UNKNOWN";
        }
        public Type TargetPropertyType(ISessionService session, ApprovalCondition cond)
        {
            if(cond.Type == ApprovalCondition.PropertyClassTypes.ComputedValue)
            {
                var process = cond._EntityProcess as EntityProcess;
                if (process == null)
                {
                    if (cond.Group == null && cond.Ref == 0) { session.Data.Entry(cond).Navigation(nameof(cond.Group)).Load(); }
                    cond._EntityProcess = EntityProcess.Processes.First(f => f.EntityType.Name == cond.Group.EntityType);
                    process = cond._EntityProcess as EntityProcess;
                }
                var val = process.CustomConditionalValues.FirstOrDefault(f => f.Name == cond.CustomClass);
                if(val != null)
                {
                    return val.Type;
                }
            }
            return ConditionProperties(session, cond).FirstOrDefault(f => f.Name == cond.Property)?.PropertyType;
        }
        public PropertyInfo TargetProperty(ISessionService session, ApprovalCondition cond)
        {
            return ConditionProperties(session, cond).FirstOrDefault(f => f.Name == cond.Property);
        }
        public List<ListItem> ConditionPropertiesList(ISessionService session, ApprovalCondition cond)
        {
            var props = ConditionProperties(session, cond);
            return props.Select(s => new ListItem(s.Meta().DisplayName, s.Name, s.Meta().Icon)).ToList();
        }
        public List<PropertyInfo> ConditionProperties(ISessionService session, ApprovalCondition cond)
        {
            var type = PropertyTypeForCondition(session, cond);
            var ret = type.GetProperties().Where(w => w.IsNumber() || w.IsDate() || w.IsBaseEntity() ||  w.PropertyType == typeof(string) || w.IsEnum() || w.PropertyType == typeof(DBUser)).ToList();
            if(typeof(BaseEntity).IsAssignableFrom(type))
            {
                ret.Add(typeof(BaseEntity).GetProperty(nameof(BaseEntity.Created)));
            }
            if(type == typeof(DBUser))
            {
                ret = ret.Where(w => w.Name != "Id" && !w.Name.Contains("Stamp") && !w.Name.Contains("Password") && !w.Name.Contains("Security") && !w.Name.Contains("Normalized")).ToList();
            }
            return ret.Where(w => w.Name != "Tenant").ToList();
        }
        public Type PropertyTypeForCondition(ISessionService session, ApprovalCondition cond)
        {
            var process = cond._EntityProcess as EntityProcess;
            if (process == null)
            {
                if (cond.Group == null && cond.Ref == 0) { session.Data.Entry(cond).Navigation(nameof(cond.Group)).Load(); }
                cond._EntityProcess = EntityProcess.Processes.First(f => f.EntityType.Name == cond.Group.EntityType);
                process = cond._EntityProcess as EntityProcess;
            }

            if (cond.Type == ApprovalCondition.PropertyClassTypes.Entity)
            {
                return process.EntityType;
            }
            if (cond.Type == ApprovalCondition.PropertyClassTypes.Creator)
            {
                return typeof(DBUser);
            }
            if (cond.Type == ApprovalCondition.PropertyClassTypes.ComputedValue)
            {
                return typeof(object);
            }
            return typeof(object);
        }

        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            var cond = entity as ApprovalCondition;
            if (propertyName == nameof(ApprovalCondition.Type)) { return false; }
            if (propertyName == nameof(ApprovalCondition.PropertyComparisonDateValue) && TargetPropertyType(session, cond) != typeof(DateTime) && TargetPropertyType(session, cond) != typeof(DateTime?)) { return true; }
            if (propertyName == nameof(ApprovalCondition.PropertyComparisonValue) && (TargetPropertyType(session, cond) == typeof(DateTime) | TargetPropertyType(session, cond) == typeof(DateTime?))) { return true; }
            if (propertyName == nameof(ApprovalCondition.CustomClass) && cond.Type != ApprovalCondition.PropertyClassTypes.ComputedValue) { return true; }
            if (propertyName == nameof(ApprovalCondition.PropertyTypeName) && cond.Property == null) { return true; }
            if (propertyName == nameof(ApprovalCondition.Property) && (cond.Type != ApprovalCondition.PropertyClassTypes.Entity && cond.Type != ApprovalCondition.PropertyClassTypes.Creator)) { return true; }

            if (propertyName == nameof(ApprovalCondition.PropertyComparisonListValue) && TargetProperty(session, cond) != null && TargetProperty(session, cond).PropertyType == typeof(DBUser)) { return false; }
            if (propertyName == nameof(ApprovalCondition.PropertyComparisonValue) && TargetProperty(session, cond) != null && TargetProperty(session, cond).PropertyType == typeof(DBUser)) { return true; }
            if (propertyName == nameof(ApprovalCondition.PropertyComparisonListValue) && cond.Type == ApprovalCondition.PropertyClassTypes.CreatorGroup) { return false; }
            if (propertyName == nameof(ApprovalCondition.PropertyComparisonListValue) && !(TargetProperty(session, cond)?.IsEnum()?? false) && !(TargetProperty(session, cond)?.IsBaseEntity() ?? false)) { return true; }
            if (propertyName == nameof(ApprovalCondition.PropertyComparisonValue) && ((TargetProperty(session, cond)?.IsEnum() ??false) || (TargetProperty(session, cond)?.IsBaseEntity() ?? false))) { return true; }

            return base.PropertyIsHiden(session, entity, propertyName);
        }
    }
}
