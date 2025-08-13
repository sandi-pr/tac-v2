using MoltenCore.Data.DTO.Users;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MoltenCore.Logic
{
    public static class BaseEntityExtensions
    {
        public static EntityLogic Logic(this BaseEntity entity, ISessionService service)
        {
            return new EntityLogic(entity, service);
        }

        public static DynamicEntityLogic DynamicLogic(this DynamicEntity entity, ISessionService service)
        {
            return new DynamicEntityLogic(entity, service);
        }


       

        public static void OnPropertyChanged(this object ob, PropertyInfo pi, ISessionService session)
        {
            if (ob != null)
            {
                if (ob is BaseEntity)
                {
                    var e = ob as BaseEntity;
                    e.GetBaseEntityLogic().OnPropertyChanged(session, e, pi);
                }
                else
                {
                    var changed = ob.GetType().GetMethod("OnPropertyChanged");
                    if (changed != null)
                    {
                        try
                        {
                            changed.Invoke(ob, new object[] { pi, session });
                        }
                        catch { }
                    }
                }
            }
        }
    }

    public static class ViewModelExtensions
    {
        public static CurrentUser ToCurrentUserModel(this DBUser user)
        {
            return new CurrentUser()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Avatar = user.Avatar,
                Id = user.Id,
                UserColor = user.UserColor,
                Cover = Constants.Enums.ProfileCoversHelpers.Css(user.CoverStyle),
                Initials = user.Initials
            };
        }

        public static User ToModel(this DBUser user)
        {
            if(user == null)
            {
                return new User() { 
                    FirstName = "System",
                    LastName = "User",
                    UserColor = "#000000",
                    Initials = "S"
                };
            }
            return new User()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Avatar = user.Avatar,
                Id = user.Id,
                UserColor = user.UserColor,
                Cover = Constants.Enums.ProfileCoversHelpers.Css(user.CoverStyle),
                Initials = user.Initials
            };
        }

        public static ChatRoom ToModel(this Room room, DBUser currentUser)
        {
            var users = room.Members.Where(w => w.AssignedTo?.Id != currentUser.Id).ToList();
            var ret =  new ChatRoom()
            {
                LastMessage = room.LastMessage,
                LastMeLastMessageRecievedssage = room.LastMessageRecieved,
                LastUpdated = room.LastUpdated,
                Id = room.Id,
                User = users.FirstOrDefault()?.AssignedTo?.ToModel(),
                Name = room.Name,
                Type = room.Type.ToString()
            };

            if(users.Count == 1)
            {
                ret.Name = ret.User?.DisplayName;
            }

            return ret;
        }

        public static ChatMessage ToModel(this RoomMessage message)
        {
            return new ChatMessage()
            {
                Message = message.Message,
                Created = message.Created,
                Creator = message.Creator.ToModel(),
                Id = message.Id
            };
        }

        public static Data.DTO.Users.Notification ToModel(this Data.SQL.Entities.System.Notification not)
        {
            return new Data.DTO.Users.Notification()
            {
                Seen = not.Seen,
                Message = not.Message,
                Clicked = not.Clicked,
            };
        }

        public static IEnumerable<List<T>> SplitList<T>(this List<T> locations, int nSize = 30)
        {
            for (int i = 0; i < locations.Count; i += nSize)
            {
                yield return locations.GetRange(i, Math.Min(nSize, locations.Count - i));
            }
        }
    }

    public static class ServiceProviderHelpers
    {

        public static BaseDB GetDBService(this IServiceProvider serviceProvider)
        {
            var dbContexts = BaseDB.AllTypes.Where(w => w.BaseType == typeof(BaseDB));
            return serviceProvider.GetService(dbContexts.FirstOrDefault()) as BaseDB;
        }

        public static T GetTypeService<T>(this IServiceProvider serviceProvider)
        {
            return (T)serviceProvider.GetService(typeof(T));
        }
    }

    
    
}
