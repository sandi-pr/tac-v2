using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static MoltenCore.Data.SQL.Entities.System.WorkingHoursMemberComponent;

namespace Zway.Omni.Portal.Logic.Entities.Procurement
{
    public class WorkingHoursMemberComponentLogic : BaseEntityLogic<WorkingHoursMemberComponent>
    {
        public WorkingHoursMemberComponentLogic(Type type) : base(type) { }
        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            var item = entity as WorkingHoursMemberComponent;
            if (item.UserType == UserOrGroupType.Individual)
            {
                if (propertyName == nameof(item.Group)) { return true; }
            }
            if (item.UserType == UserOrGroupType.Group)
            {
                if (propertyName == nameof(item.User)) { return true; }
            }

            return false;
        }



        //    public override void OnUpdateOrCreate(ISessionService session, BaseEntity entity)
        //    {
        //        var customer = entity as Customer;
        //        customer.FirstName = customer.FirstName?.ToLower().AddCapital();
        //        customer.LastName = customer.LastName?.ToLower().AddCapital();
        //        customer.MiddleName = customer.MiddleName?.ToLower().AddCapital();
        //        if (customer.Type == CustomerType.Individual)
        //        {
        //            customer.Name = (customer.FirstName ?? "") + " " + (customer.LastName ?? "");
        //        }
        //        else
        //        {
        //            customer.Name = customer.BusinessName;
        //        }
        //    }
        //    public override void AfterCreate(ISessionService session, BaseEntity entity)
        //    {
        //        var customer = entity as Customer;
        //        customer.FirstName = customer.FirstName?.ToLower().AddCapital();
        //        customer.LastName = customer.LastName?.ToLower().AddCapital();
        //        customer.MiddleName = customer.MiddleName?.ToLower().AddCapital();
        //        if (customer.Type == CustomerType.Individual)
        //        {
        //            customer.Name = (customer.FirstName ?? "") + " " + (customer.LastName ?? "");
        //        }
        //        else
        //        {
        //            customer.Name = customer.BusinessName;
        //        }
        //    }

        //    public override List<CommunicationOption> CommunicationOptions(ISessionService session, BaseEntity parent)
        //    {
        //        try
        //        {
        //            var customer = parent as Customer;
        //            var ret = base.CommunicationOptions(session, parent);

        //            if (customer.Contacts == null) { session.Data.Entry(customer).Collection(nameof(customer.Contacts)).Load(); }

        //            foreach (var contact in customer.Contacts)
        //            {
        //                if (contact.Email != null)
        //                {
        //                    ret.Add(new CommunicationOption()
        //                    {
        //                        Name = contact.Email + "[" + contact.Name + "]",
        //                        Value = contact.Email,
        //                        Method = CommunicationMethods.Email,
        //                        EntityId = contact.Id.ToString()
        //                    });
        //                }
        //                if (contact.Mobile != null)
        //                {
        //                    ret.Add(new CommunicationOption()
        //                    {
        //                        Name = contact.Mobile + " [" + contact.Name + "]",
        //                        Value = contact.Mobile,
        //                        Method = CommunicationMethods.SMS,
        //                        EntityId = contact.Id.ToString()
        //                    });
        //                }
        //                if (contact.Landline != null)
        //                {
        //                    ret.Add(new CommunicationOption()
        //                    {
        //                        Name = contact.Landline + " [" + contact.Name + "]",
        //                        Value = contact.Landline,
        //                        Method = CommunicationMethods.SMS,
        //                        EntityId = contact.Id.ToString()
        //                    });
        //                }
        //            }

        //            return ret;
        //        }
        //        catch
        //        {

        //        }

        //        return new List<CommunicationOption>();
        //    }
    }
}
