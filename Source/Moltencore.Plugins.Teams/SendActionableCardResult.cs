using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Plugins.Teams
{
    public  class SendActionableCardResult
    {
        public bool Success { get; internal set; }
        public Exception Error { get; internal set; }
        public HttpResponseMessage Response { get; internal set; }
    }
}
