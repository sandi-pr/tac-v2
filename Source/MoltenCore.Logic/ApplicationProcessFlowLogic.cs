using MoltenCore.Attributes;
using MoltenCore.Constants;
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
using static MoltenCore.Data.SQL.Entities.System.ApplicationProcessFlow;

namespace Zway.Omni.Portal.Logic.Entities.Procurement
{
    public class ApplicationProcessFlowLogic : BaseEntityLogic<ApplicationProcessFlow>
    {
       public ApplicationProcessFlowLogic(Type type) : base(type) { }
    }
}
