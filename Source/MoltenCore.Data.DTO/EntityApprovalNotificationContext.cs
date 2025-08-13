using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.DTO
{
    public class EntityApprovalNotificationContext
    {
        public string EntityType { get; set; }
        public Guid EntityId { get; set; }
        public string Stage { get; set; }
        public string Sender { get; set; }
    }
}
