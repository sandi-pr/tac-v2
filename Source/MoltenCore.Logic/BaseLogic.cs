using MoltenCore.Data.SQL;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class BaseLogic : IDisposable 
    {
        public static int ActiveCount { get; set; }
        public static object locker = new object();

        public void Dispose()
        {
            Session = null;
            User = null;
        }

        public DBUser User;
        public ISessionService Session;
        public BaseDB Data
        {
            get
            {
                return Session?.Data;
            }
        }

        public void SaveChanges()
        {
            Session.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await Session.SaveChangesAsync();
        }


        public BaseLogic(DBUser user, ISessionService session)
        {
            User = user;
            Session = session;
            
        }

    }
}
