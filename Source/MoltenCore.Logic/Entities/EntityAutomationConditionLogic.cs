using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class EntityAutomationConditionLogic : BaseEntityLogic<EntityAutomationCondition>
    {
        public EntityAutomationConditionLogic(Type type) : base(type) { }
        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            var at = entity as EntityAutomationCondition;
            if (at.Type == EntityAutomationCondition.Types.PropertyValue)
            {
                if (propertyName == nameof(at.Property))
                {
                    return false;
                }
                if (propertyName == nameof(at.PropertComparisonValue))
                {
                    return false;
                }
                if (propertyName == nameof(at.PropertyConditionType))
                {
                    return false;
                }
            }
            return true;
        }

        public override List<ListItem> GetDropdownDataSource(ISessionService session, BaseEntity entity, string property)
        {
            var action = entity as EntityAutomationCondition;

            if (property == nameof(action.Property))
            {
                var t = BaseDB.DataTypes.First(f => f.Name == action.Automation.ParentType);
                var allowedTypes = new Type[] { };
                if (action.PropertyConditionType == PropertyConditionTypes.Equal)
                {
                    allowedTypes = new Type[] { typeof(string), typeof(Guid), typeof(int), typeof(decimal), typeof(long), typeof(float), typeof(DateTime), typeof(Enum), typeof(bool) };
                }
                if (action.PropertyConditionType == PropertyConditionTypes.GreaterThan || action.PropertyConditionType == PropertyConditionTypes.LessThan)
                {
                    allowedTypes = new Type[] { typeof(int), typeof(decimal), typeof(long), typeof(float), typeof(DateTime), typeof(Enum) };
                }

                var ret = new List<ListItem>();
                ret.AddRange(t.GetProperties().Where(w => allowedTypes.Contains(w.PropertyType)).Select(s => new ListItem(s.Meta().DisplayName, s.Name, s.Meta().Icon)));
                if(allowedTypes.Contains(typeof(Enum)))
                {
                    ret.AddRange(t.GetProperties().Where(w => w.PropertyType.IsEnum).Select(s => new ListItem(s.Meta().DisplayName, s.Name, s.Meta().Icon)));
                }
                return ret;
            }

            return base.GetDropdownDataSource(session, entity, property);
        }
    }
}
