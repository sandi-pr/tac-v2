using MoltenCore.Attributes;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using MoltenCore.Constants.Enums;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
    App = "System",
    AutoNav = AutoNav.None,
    Name = "Notification",
        AuditTrail =false,
    Description = "Used to send alert messages to users about system events.",
    Plural = "Notifications",
    Icon = "fad fa-bell")
]
    public class Notification : BaseEntity
    {
        public Notification() : base()
        {

        }
        [MaxLength(250)]
        public string Handler { get; set; }
        public Guid? ModelId { get; set; }
        [MaxLength(100)]
        public string ModelType { get; set; }
        [MaxLength(4000)]
        public string ModelPayload { get; set; }

        public T GetModel<T>()
        {
            if (ModelPayload == null) { return (T)Activator.CreateInstance(typeof(T)); }
            try
            {
                return JsonConvert.DeserializeObject<T>(ModelPayload);
            }
            catch {
                return (T)Activator.CreateInstance(typeof(T));
            }
        }

        public void SetEntityData(BaseEntity entity)
        {
            ModelId = entity?.Id;
            ModelType = entity.GetType().Name;
        }

        public void SaveModel(object model)
        {
            ModelPayload = JsonConvert.SerializeObject(model);
        }

        public bool Seen { get; set; }
        public bool Clicked { get; set; }
        [MaxLength(500)]
        public string Message { get; set; }
        [MaxLength(250)]
        public string Title { get; set; }
        [Icon]
        public string Icon { get; set; }
    }
}
