using MoltenCore.Data.DTO.Security;
using System;
using System.Collections.Concurrent; 
using System.Collections.Generic;
using System.Linq; 
using System.Text;

namespace MoltenCore.Web
{
    public class HubManager
    {
        public static ConcurrentDictionary<string, ConnectedHub> Connections = new ConcurrentDictionary<string, ConnectedHub>();

        public static int ActiveConnections => Connections.ToArray().Where(w => w.Value != null).Count();
        public static int ActivtHubs => Connections.ToArray().Where(w => w.Value != null).GroupBy(g => g.Value.HubType).Count();
    }
}
