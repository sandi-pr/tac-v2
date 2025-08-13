using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.Linq;

namespace MoltenCore.Logic
{
    public class TeamLogic : BaseEntityLogic<Team>
    {
        public TeamLogic(Type type) : base(type) { }

        public override IQueryable<BaseEntity> DefaultQuery(BaseDB db, ISessionService session, bool includeParents = false)
        {
            return db.Set<Team>()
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
            var model = entity as Team;
            var db = session.Data as BaseDB;

            if (model?.Ref != default && model.Leader == null)
            {
                model.Leader = db.Set<Team>()
                                .Where(t => t.Ref == model.Ref)
                                .Select(t => t.Leader)
                                .FirstOrDefault();
            }
        }

    }
}
