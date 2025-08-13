using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class DictionaryItemLogic : BaseEntityLogic<DictionaryItem>
    {
        public DictionaryItemLogic(Type type) : base(type) { }

        public override void Setup()
        {
            base.Setup();

        }

        public override void OnPropertyChanged(ISessionService session, BaseEntity entity, PropertyInfo prop)
        {
            if (prop.Name == nameof(DictionaryItem.Name)) { (entity as DictionaryItem).Value = (entity as DictionaryItem).Name; }
            base.OnPropertyChanged(session, entity, prop);
        }

        public override bool PropertyIsReadOnly(ISessionService session, BaseEntity entity, string propertyName)
        {
            if(entity.Ref > 0)
            {
                if (propertyName == nameof(DictionaryItem.Value)) { return true; }
            }
            return base.PropertyIsReadOnly(session, entity, propertyName);
        }
    }
}
