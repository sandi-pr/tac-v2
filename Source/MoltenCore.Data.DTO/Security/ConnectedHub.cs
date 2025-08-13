using MoltenCore.Data.DTO.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.DTO.Security
{
    public class ConnectedHub
    {
        public string Id { get; set; }
        public Type HubType { get; set; }
        public string Hub { get; set; }
        public string Email { get; set; }
        public string UserId { get; set; }
        public string DeviceId { get; set; }
        public bool IsAuthenticated { get; set; }
        public DateTime Connected { get; set; }
        public string Ip { get; set; }

        public Dictionary<Guid, Action<object>> OutstandingCallbacks = new Dictionary<Guid, Action<object>>();

        public void Await(Guid id, Action<object> p)
        {
            OutstandingCallbacks[id] = p;
        }

        public void Returned(Guid id, object response)
        {
            if(OutstandingCallbacks.ContainsKey(id))
            {
                OutstandingCallbacks[id](response);
                OutstandingCallbacks.Remove(id);
            }
        }
    }
}
