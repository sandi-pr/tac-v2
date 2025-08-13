using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System.DataStore;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public static class HistoryLogic
    {
        public static List<HistoryItem> History(ISessionService session, DBUser user = null)
        {
            using(var db = session.NewContext())
            {
                if (user == null) { user = session.CurrentUser; }
         
                var ds = new DataStoreLogic(session);
                var items = ds.GetAll<HistoryItem>(user, "History", db).OrderByDescending(o => o.Date).ToList();
                Task.Run(async delegate
                {
                    using (var nSession = session.NewSession())
                    {
                        var kill = items.Skip(20).Select(s => s.Id);
                        var all = nSession.Data.Set < DataStoreEntity>().Where(w => kill.Contains(w.Id)).Include(s => s.Values).ToList();
                        foreach (var item in all)
                        {
                            var status = await item.Logic(nSession).Delete();
                        }
                        nSession.SaveChanges();
                    }
                });
                return items.Take(20).ToList();
            }
        }

        public static void AddHistory(ISessionService session, string url)
        {
            var uu = session.CurrentUser?.Id;
            if (uu == null) { return; }
            Task.Run(delegate { 
                using (var db = session.NewContext())
                {
                    var user = db.Users.Include(s => s.Tenant).Single(s => s.Id == uu);
                    HistoryItem item = null;
                    var u = new Uri(url);
                    var mainP = u.AbsolutePath.ToLower();


                     if (mainP.Contains("/core/view/user/messaging"))
                    {
                        item = new HistoryItem()
                        {
                            Url = "/core/view/user/messaging",
                            Date = DateTime.Now,
                            ViewType = "special",
                            Type = "Communication",
                            Icon = "fad fa-comments",
                            EntityTitle = "Messenger"
                        };
                    }
                    else if (mainP.Contains("/core/view/user/calendar"))
                    {
                        item = new HistoryItem()
                        {
                            Url = "/core/view/user/messaging",
                            Date = DateTime.Now,
                            ViewType = "special",
                            Type = "Productivity",
                            Icon = "fad fa-calendar",
                            EntityTitle = "Calendar"
                        };
                    }
                    else if (mainP.Contains("/core/view/user/calendar"))
                    {
                        item = new HistoryItem()
                        {
                            Url = "/core/view/user/tasks",
                            Date = DateTime.Now,
                            ViewType = "special",
                            Type = "Productivity",
                            Icon = "fad fa-tasks",
                            EntityTitle = "Task Lists"
                        };
                    }
                   else if (mainP.StartsWith("/core/view"))
                    {
                        var split = mainP.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries);
                        item = new HistoryItem()
                        {
                            Url = new Uri(url).PathAndQuery,
                            Date = DateTime.Now,
                            Group = split[2].AddCapital(),
                            Name = split[3].AddCapital(),
                            ViewType = "controllerpath",
                            Type = "System",
                            Icon = "fad fa-globe"
                        };

                        if(split.Count() == 5)
                        {
                            item.ReferenceId = split[4];
                        }
                    }
                    else if (mainP.StartsWith("/core/") && (mainP.EndsWith("/home") || mainP.EndsWith("/home/")))
                    {

                    }
                    else if (mainP.StartsWith("/core/") && (mainP.Contains("/details/")))
                    {
                        item = new HistoryItem()
                        {
                            Url = new Uri(url).PathAndQuery,
                            Date = DateTime.Now,
                            Type = mainP.Split(new string[] { "/core/" }, StringSplitOptions.RemoveEmptyEntries).Last().Split(new string[] { "/details/" }, StringSplitOptions.RemoveEmptyEntries).First(),
                            ReferenceId = mainP.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries).Last(),
                            ViewType = "details"
                        };
                        item.Type = BaseDB.GetDBTypeFromName(item.Type).Name;
                        var logic = BaseDB.GetDBTypeFromName(item.Type).GetBaseEntityLogic();
                        var entity = logic.GetModel(db,session, item.ReferenceId, true);
                        item.EntityTitle = entity?.ToString() ?? "No Name";
                        item.Icon = entity.GetType().Meta().Icon;
                    }

                    if(item != null)
                    {
                        var ds = new DataStoreLogic(session);
                        ds.Save(url,item, user,  "History", db);
                    }
                }
            });
        }
    }
}
