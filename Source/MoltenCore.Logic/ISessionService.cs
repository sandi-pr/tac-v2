using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public interface ISessionService: IDisposable
    {
        IApplicationLifetime AppLifetime { get; }
        void PopulateThread();
        Task SyncClaims(DBUser user);
        bool HasDisposed { get;  }
        DBUser CurrentUser { get; }
        bool IsAuthenticated { get; } 
        BaseDB Data { get; }
        DBPermissionLogic DataPermissions { get; }
        UserManager<DBUser> UserManager { get;  }
        string CurrentUsername { get; }
        RoleManager<IdentityRole> RoleManager { get; }
        SignInManager<DBUser> SignInManager { get;  }
        public DBUser GetUserFromId(string id);
        public IHubContext<T> GetHub<T>() where T : Hub;
        public Tenant CurrentTenant { get; }

        public DBUser GetUserFromEmail(string email);

        Task<bool> AddUserToRole(string role, DBUser user);
        BaseDB NewContext();
        ISessionService NewSession();
        Task<bool> RemoveUserFromRole(string role, DBUser user);

        Task<bool> AddUserToRole(string role);

        Task<bool> RemoveUserFromRole(string role); 

        bool IsInRole(string role, DBUser user);

        bool RoleExists(string role);

        List<string> Roles(DBUser user);
        List<string> RolesAsync();

        bool IsInRole(string role);

        bool IsInAnyRoles(string roles);

        bool IsInAnyRoles(IEnumerable<string> roles);
        void SaveChanges(bool final = false);
        Task SaveChangesAsync(bool final = false);
        string RootPath { get; }
        string WWWPath { get; }
        string WebUploadPath { get; }
        string PrivateUploadPath { get; }
        bool IsAdmin { get; }
        bool IsSuperAdmin { get; }
        bool IsMoltenMouse { get; }
        Dictionary<string,object> DataStoreCacheForEntities { get; set; }

        string ConvertToWebPath(string filePath);
        string ConvertToFilePath(string webPath);
        BaseEntity GetModel(string type, Guid id, bool includeParent = false);
        BaseEntity GetModel(string type, string id, bool includeParent = false);
        IQueryable<BaseEntity> GetModels(string type,  bool includeParent = false, BaseDB db = null);

        void SetSessionUser(DBUser user);
    }
}
