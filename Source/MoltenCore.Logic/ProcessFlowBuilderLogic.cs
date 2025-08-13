using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using static MoltenCore.Data.SQL.Entities.System.ProcessFlowBuilder;

namespace Zway.Omni.Portal.Logic.Entities.Procurement
{
    public class ProcessFlowBuilderLogic : BaseEntityLogic<ProcessFlowBuilder>
    {
        public ProcessFlowBuilderLogic(Type type) : base(type) { }

        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            var item = entity as ProcessFlowBuilder;
            if (item.IsJobRequest == false)
            {
                if (propertyName == nameof(item.PicJobRequest)) { return true; }
                //if (propertyName == nameof(item.Approver)) { return true; }
            }

            return false;
        }

        public override async void AfterCreate(ISessionService session, BaseEntity entity)
        {
            // Debugging awal
            Trace.WriteLine("Starting AfterCreate method...");

            var data = entity as ProcessFlowBuilder;
            var db = session.Data as BaseDB;

            if (data == null)
            {
                Trace.WriteLine("Error: entity is not of type ProcessFlowBuilder.");
                return;
            }

            // Debugging data dari entity
            Trace.WriteLine($"ProcessFlowBuilder details: PIC: {data.PicJobRequest}");

            if (data.IsJobRequest == true)
            {
                Trace.WriteLine("Creating steps for Job Request...");
                try
                {
                    await CreateStepsAndMembers(session, data, db);
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"Error in CreateStepsAndMembers: {ex.Message}");
                }

                // Create steps and members
                //Task.Run(() => CreateStepsAndMembers(session, data, db)).ContinueWith(task =>
                //{
                //    if (task.Exception != null)
                //    {
                //        Trace.WriteLine($"Error in CreateStepsAndMembers: {task.Exception.Message}");
                //    }
                //    else
                //    {
                //        Trace.WriteLine("Steps and members created successfully.");
                //    }
                //});
            }
            else
            {
                Trace.WriteLine("Skipping step creation for non-Job Request.");
            }
        }

        private async Task<Task> CreateStepsAndMembers(ISessionService session, ProcessFlowBuilder data, BaseDB db)
        {
            //var step1 = new ProcessFlowBuilderItem()
            //{
            //    StepName = "Approver",
            //    Tenant = session.CurrentTenant,
            //    ProcessFlowBuilder = data
            //};
            var step2 = new ProcessFlowBuilderItem()
            {
                StepName = "PIC",
                Tenant = session.CurrentTenant,
                ProcessFlowBuilder = data
            };

            Trace.WriteLine("Created ProcessFlowBuilderItem for Approver and PIC.");

            //db.Add(step1);
            db.Add(step2);

            //var memberApprover = new UserOrGroup()
            //{
            //    UserType = UserOrGroup.UserOrGroupType.Individual,
            //    ProcessRole = UserOrGroup.ProcessRoleType.Approvers,
            //    User = data.Approver,
            //    Tenant = session.CurrentTenant,
            //    ProcessFlowBuilderItem = step1
            //};

            var memberPIC = new UserOrGroup()
            {
                UserType = UserOrGroup.UserOrGroupType.Individual,
                ProcessRole = UserOrGroup.ProcessRoleType.Notifications,
                User = data.PicJobRequest,
                Tenant = session.CurrentTenant,
                ProcessFlowBuilderItem = step2
            };

            //db.Add(memberApprover);
            db.Add(memberPIC);

            Trace.WriteLine($"Created UserOrGroup for PIC (User: {data.PicJobRequest}).");

            Trace.WriteLine("Changes have been saved to the database.");

            return Task.CompletedTask;
        }
    }
}
