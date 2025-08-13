using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.None,
Name = "User Feed",
Description = "A feed of comments and other social related items attached to a users profile.",
Plural = "User Feeds",
Icon = "fad fa-bull-horn")]
    public class UserFeed : BaseEntity
    {
        public UserFeed() : base()
        {

        }

    }
}
