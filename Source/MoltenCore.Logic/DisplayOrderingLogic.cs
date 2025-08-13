using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public  class DisplayOrderingLogic
    {
        ISessionService Session { get; set; }
        public DisplayOrderingLogic(ISessionService session)
        {
            Session = session;
        }

        public List<DisplayOrderDTO> GetOrder(string context)
        {
            return Session.Data.Set<DisplayOrderItem>().Where(w => w.ContextName == context).Select(s => new DisplayOrderDTO() { Model = s.ModelId, DisplayOrder = s.Index }).ToList();
        }

        public void Cleanup(string context, List<Guid> items)
        {
            var ctx = Session.NewContext();
            var tenant = ctx.Set<Tenant>().FirstOrDefault(f => f.Id == Session.CurrentTenant.Id);
            var rows = ctx.Set<DisplayOrderItem>().Where(w => w.ContextName == context).ToList();
            var toDelete = rows.Where(w => !items.Contains(w.ModelId)).ToList();
            var toAdd = items.Where(w => !rows.Any(a => a.ModelId == w)).ToList();
            foreach(var item in toAdd)
            {
                var ii = new DisplayOrderItem() {ContextName = context, ModelId = item, Tenant = tenant };
                ctx.Add(ii);
            }
            ctx.RemoveRange(toDelete);
            rows = ctx.Set<DisplayOrderItem>().Where(w => w.ContextName == context).ToList();
            var i = 0;
            foreach(var row in rows.OrderBy(o => o.Index))
            {
                row.Index = i;
                i++;
            }
            ctx.PushChanges();
        }

        public void SetIndex(string context, Guid item, int index)
        {
            var ctx = Session.NewContext();
            var tenant = ctx.Set<Tenant>().FirstOrDefault(f => f.Id == Session.CurrentTenant.Id);
            var items = ctx.Set<DisplayOrderItem>().Where(w => w.ContextName == context).ToList();
            if (items.Any(a => a.ModelId == item))
            {
                var row = items.First(a => a.ModelId == item);
                var after = items.Where(w => w.Index >= index);
                foreach(var a in after)
                {
                    a.Index = a.Index + 1;
                }
                row.Index = index;
            }
            else
            {
                var row = new DisplayOrderItem() { ContextName = context, Index = index, ModelId = item, Tenant = tenant };
                var after = items.Where(w => w.Index >= index);
                foreach (var a in after)
                {
                    a.Index = a.Index + 1;
                }
                ctx.Add(row);
            } 
            ctx.PushChanges();
        }

        public class DisplayOrderDTO
        {
            public Guid Model { get; internal set; }
            public int DisplayOrder { get; internal set; }
        }
    }
}
