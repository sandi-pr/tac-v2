using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MoltenCore.Web
{
    public static class Extensions
    {
        public static void OnPropertyChanged(this object ob, PropertyInfo pi, ISessionService session)
        {
            if (ob != null) {
                if(ob is BaseEntity)
                {
                    var e = ob as BaseEntity;
                    e.GetBaseEntityLogic().OnPropertyChanged(session, e, pi);
                }
                else
                {
                    var changed = ob.GetType().GetMethod("OnPropertyChanged");
                    if(changed != null)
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
}
