using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.System.DataStore;

namespace MoltenCore.Data.SQL.Entities.System { 
    [TypeMeta(App = "My Centre", AutoNav = AutoNav.None, Name = "My Action", Description = "Allows users to Approval from workflow.", Plural = "My Actions", ShowInfoPanel = true, GranularPermissions = true, Icon = "fad fa-tasks")]
    public class MyActionCenter : BaseEntity
    {
        public class ReadOnlyAfterCreated : IConditionalReadOnly
        {
            public bool IsReadOnly(object session, object context)
            {
                if ((context as MyActionCenter).Ref > 0)
                {
                    return true;
                }

                return false;
            }
        }
        /// <summary>
        /// Primary Fields For Dynamic Model
        /// </summary>

        [PropMeta(ShowOnTable = true, DisplayName = "Request"), MaxLength(400)]
        public string ModelType { get; set; }

        public Guid ModelId { get; set; }

        [PropMeta(ShowOnTable = true)]
        public string Detail { get; set; }

        /// <summary>
        /// Application Proess Flow Relation table.
        /// </summary>
        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true, Help = "Application Process Flow Relation table."), ReadOnly]
        public virtual ApplicationProcessFlow ApplicationProcessFlow { get; set; }

        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true, Help = "Status My Action."), EnumDataType(typeof(MyActionStatus))]
        public MyActionStatus Status { get; set; } = MyActionStatus.Pending;
        public virtual IList<DataStoreValue> Details { get; set; } = new List<DataStoreValue>();

    }
    public enum MyActionStatus
    {
        Requested,
        Pending,
        Approved,
        Rejected
    }

}
