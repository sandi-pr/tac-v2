using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI;

namespace MoltenCore.Logic
{
    public class MyActionCenterLogic : BaseEntityLogic<MyActionCenter>
    {
        public MyActionCenterLogic(Type type) : base(type) { }

        public static BaseEntity SetModelStatus(BaseEntity model, Enum targetStatus)
        {
            Trace.WriteLine($"SetModelStatus called with targetStatus: {targetStatus}");
            Trace.WriteLine($"SetModelStatus with model: {model.GetType().Name}");

            var statusProp = model.GetType().GetProperty("Status");
            if (statusProp == null)
            {
                throw new InvalidOperationException("Property 'Status' tidak ditemukan di model.");
            }

            var currentValue = statusProp.GetValue(model);
            var targetEnumType = statusProp.PropertyType;

            if (!Enum.IsDefined(targetEnumType, targetStatus))
            {
                throw new ArgumentException($"Status '{targetStatus}' tidak valid untuk tipe enum '{targetEnumType.Name}'.");
            }

            if (!Equals(currentValue, targetStatus))
            {
                var convertedStatus = Enum.Parse(targetEnumType, targetStatus.ToString());
                statusProp.SetValue(model, convertedStatus);
            }

            return model;
        }

        public override void Setup()
        {
            CoreLogic.TypeActions.RegisterInstanceAction(typeof(MyActionCenter), CreateStatusAction(
                "Approve",
                MyActionStatus.Approved,
                WebIcon.Duotone.Check,
                "Successfully approved the request."
            ), "Succesfully to Approved the Request.",
                 (session, instance) =>
                 {
                     var input = instance as MyActionCenter;
                     return input.Status == MyActionStatus.Pending;
                 }
            );

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(MyActionCenter), CreateStatusAction(
                "Reject",
                MyActionStatus.Rejected,
                WebIcon.Duotone.XRay,
                "Successfully rejected the request."
            ), "Succesfully to Reejected the Request.",
                 (session, instance) =>
                 {
                     var input = instance as MyActionCenter;
                     return input.Status == MyActionStatus.Pending;
                 }
            );
        }

        private static CoreLogic.TypeActions.EntityInstanceAction CreateStatusAction(
            string label,
            MyActionStatus targetStatus,
            WebIcon icon,
            string successMessage)
        {
            return new CoreLogic.TypeActions.EntityInstanceAction(
                label,
                icon,
                async (ui, instance) =>
                {
                    var session = ui.Session;
                    var db = session.Data;
                    var input = instance as MyActionCenter;

                    var modelType = BaseDB.GetDBTypeFromName(input.ModelType);
                    var model = await db.Set(modelType).FirstAsync(w => EF.Property<Guid>(w, "Id") == input.ModelId);

                    if (model == null)
                    {
                        await ui.Alert("Error", $"Model with ID '{input.ModelId}' not found.");
                        return new EntityActionResult(false);
                    }

                    SetModelStatus(model, targetStatus);
                    input.Status = targetStatus;

                    await db.SaveChangesAsync();
                    await ui.Alert("Success", successMessage);
                    return new EntityActionResult(true);
                }
            );
        }
    }
}
