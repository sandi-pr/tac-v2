using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(Icon = "fad fa-bullhorn", AutoNav = AutoNav.None, CanBeCreated = false, CanBeDeleted = false, CanBeEdited = false)]
    public class CommunicationLog : BaseEntity
    {
        [PropMeta(ShowOnTable = true, ShowOnInfo = true), Indexable, MaxLength(400)]
        public string Subject { get; set; }

        [PropMeta(ShowOnInfo = true),DataType(DataType.Html), MaxLength(30000)]
        public string Message { get; set; }
        [PropMeta(ShowOnInfo = true)]
        public bool Sensitive { get; set; }

         [PropMeta(ShowOnTable = true, ShowOnInfo = true),Indexable]
        public Types Type { get; set; }

        [PropMeta(ShowOnInfo = true), MaxLength(9000)]
        public string Error { get; set; }
        [PropMeta(ShowOnTable = true, ShowOnInfo = true), Indexable]
        public bool Success { get; set; }

        [PropMeta(ShowOnTable = true, ShowOnInfo = true), Indexable]
        public CommunicationMethods Method { get; set; }

        [PropMeta(ShowOnTable = true, ShowOnInfo = true), Indexable, MaxLength(100)]
        public string To { get; set; }

        [PropMeta(ShowOnInfo = true), MaxLength(8000)]
        public string JsonData { get; set; }

        [MaxLength(500), Indexable]
        public string ConnectedModelIds { get; set; }

        public void SetModelIds(IEnumerable<Guid> ids)
        {
            ConnectedModelIds = string.Join(",", ids ?? new List<Guid>());
        }

  

        public enum Types
        {
            Security,
            Custom,
            Notification,
            Report,
            Account,
            Process,
            Manual,
            Automation
        }
    }
}
