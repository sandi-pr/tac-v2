using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class UserGroupLogic : BaseEntityLogic<UserGroup>
    {
        public UserGroupLogic(Type type) : base(type) { }

        public override void Setup()
        {
            base.Setup();

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(UserGroup), new CoreLogic.TypeActions.EntityInstanceAction("Add Member", WebIcon.Duotone.List, async (ui, instance) => {
                var group = instance as UserGroup;
                var users = ui.Session.Data.Users.OrderBy(o => o.FirstName).ToList();
                var members = RoleLogic.UsersInGroup(ui.Session, group).Select(s => s.Id);
                users = users.Where(w => !members.Contains(w.Id)).ToList();
                var userToadd = await ui.UserPicker("Add User", users);
                if (userToadd.Confirmed)
                {
                    await ui.Session.AddUserToRole(group.RoleKey, users.FirstOrDefault(f => f.Id == userToadd.User.Id));
                }
                return new EntityActionResult(true);
            }), "Add a new member to the group.", (session, model) => {
                return true;
            });
        }

        public override int GetImagesCount(BaseDB db, BaseEntity entity)
        {
            return base.GetImagesCount(db, entity);
        }
    }
}
