using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class TenantLogic : BaseEntityLogic<Tenant>
    {
        public TenantLogic(Type type) : base(type) { }

        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            var tenant = entity as Tenant;
            if (tenant.EmailProvider != Tenant.EmailProviders.CustomSMTP && propertyName.Contains("SMTP"))
            {
                return true;
            }
            if (tenant.EmailProvider != Tenant.EmailProviders.Exchange && propertyName.Contains("Exchange"))
            {
                return true;
            }
            return base.PropertyIsHiden(session, entity, propertyName);
        }
    }
}
