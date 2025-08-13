using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.Linq;

namespace MoltenCore.Logic
{
    public class DepartmentLogic : BaseEntityLogic<Department>
    {
        public DepartmentLogic(Type type) : base(type) { }

        public override IQueryable<BaseEntity> DefaultQuery(BaseDB db, ISessionService session, bool includeParents = false)
        {
            return db.Set<Department>()
                     .Include(d => d.Leader)
                     .Cast<BaseEntity>();
        }

        public override void BeforeRenderEditForm(ISessionService session, BaseEntity entity)
        {
            base.BeforeRenderEditForm(session, entity);
            LoadNavigationProperties(session, entity);
        }

        public override void LoadNavigationProperties(ISessionService session, BaseEntity entity)
        {
            var model = entity as Department;
            var db = session.Data as BaseDB;

            if (model?.Ref != default && model.Leader == null)
            {
                model.Leader = db.Set<Department>()
                                .Where(t => t.Ref == model.Ref)
                                .Select(t => t.Leader)
                                .FirstOrDefault();
            }
        }

    }
}
