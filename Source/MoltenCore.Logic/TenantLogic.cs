using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL; 
using MoltenCore.Data.SQL.Entities.System; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Logic
{
    public static class TenantExtensions
    {
        private static TenantLogic Cache { get; set; }
        public static TenantLogic TenantLogic(this Tenant tenant)
        {
            if (Cache != null) { return Cache; }
            var types = BaseDB.AllTypes;
            var logicTypes = types.Where(w => typeof(TenantLogic).IsAssignableFrom(w));
            Type t = null;
            if (logicTypes.Count() == 1)
            {
                t = logicTypes.First();
            }
            else
            {
                t = logicTypes.Where(w => w != typeof(TenantLogic)).Last();
            }
            Cache = Activator.CreateInstance(t) as TenantLogic;
            return Cache;
        }
    }
    public class TenantLogic
    {
        public TenantLogic() : base()
        {
            InternalInit();
            Init();
        }

        private void InternalInit()
        {

        }

        public virtual void Init()
        {

        }

        public virtual T GetTenantSetting<T>(ISessionService session, Tenant tenant) where T : IDataStoreEntity
        {
            if (tenant == null) { return default(T); }
            var dsLogic = new DataStoreLogic(session);
            var ret = dsLogic.Get<T>(tenant, typeof(T).Name, "TenantSettings");
            if (ret == null) { ret = (T)Activator.CreateInstance(typeof(T)); }
            return ret;
        }

        public virtual object GetTenantSetting(ISessionService session, Tenant tenant, Type type)
        {
            return this.GetType().GetMethods().Where(w => w.Name == "GetTenantSetting" && w.IsGenericMethod).FirstOrDefault().MakeGenericMethod(type).Invoke(this, new object[] { session,tenant});
        }

        public virtual void SetTenantSetting(ISessionService session, Tenant tenant, object model)
        {
            if (tenant == null) { return; }
            var dsLogic = new DataStoreLogic(session);
            dsLogic.Save(model.GetType().Name, model, tenant, "TenantSettings");
        }

        public virtual List<CoreLogic.TypeActions.EntityInstanceAction> Actions(ISessionService session, Tenant tenant, ActionLocations location)
        {
            var actions = new List<CoreLogic.TypeActions.EntityInstanceAction>();
            if (location == ActionLocations.Manager)
            {
                foreach (var action in CoreLogic.TypeActions.TenantManagerActions())
                {
                    if (action.ShouldShow(session, tenant))
                    {
                        actions.Add(action.Action);
                    }
                }
            }

            return actions;
        }

        public enum ActionLocations
        {
            Manager
        }
    }
}
