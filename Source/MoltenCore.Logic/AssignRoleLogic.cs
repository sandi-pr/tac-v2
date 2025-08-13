using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.Linq;

namespace MoltenCore.Logic
{
    public class AssignRoleLogic : BaseEntityLogic<AssignRole>
    {
        public AssignRoleLogic(Type type) : base(type) { }

        public override IQueryable<BaseEntity> DefaultQuery(BaseDB db, ISessionService session, bool includeParents = false)
        {
            return db.Set<AssignRole>()
                     .Include(d => d.Person)
                     .Cast<BaseEntity>();
        }

        public override void BeforeRenderEditForm(ISessionService session, BaseEntity entity)
        {
            base.BeforeRenderEditForm(session, entity);
            LoadNavigationProperties(session, entity);
        }

        public override void LoadNavigationProperties(ISessionService session, BaseEntity entity)
        {
            var model = entity as AssignRole;
            var db = session.Data as BaseDB;

            if (model?.Ref != default && model.Person == null)
            {
                model.Person = db.Set<AssignRole>()
                                .Where(t => t.Ref == model.Ref)
                                .Select(t => t.Person)
                                .FirstOrDefault();
            }
        }

    }
}

