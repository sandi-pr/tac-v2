using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.System.DataStore;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(App = "My Centre", AutoNav = AutoNav.None, Name = "My Request", Description = "My Requests.", Plural = "My Requests", ShowInfoPanel = true, GranularPermissions = true, Icon = "fad fa-tasks")]
    public class MyRequestCenter : BaseEntity
    {
        public MyRequestCenter() : base() { }

        /// <summary>
        /// Primary Fields For Dynamic Model
        /// </summary>

        [PropMeta(ShowOnTable = true, DisplayName = "Request"), MaxLength(400)]
        public string ModelType { get; set; }

        public Guid ModelId { get; set; }

        [PropMeta(ShowOnTable = true)]
        public string Detail { get; set; }
        public virtual IList<DataStoreValue> Details { get; set; } = new List<DataStoreValue>();
    }
}
