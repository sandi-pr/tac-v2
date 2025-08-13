using System;
using System.Collections.Generic;
using System.Linq;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL;
using System.Diagnostics;
using Newtonsoft.Json;

namespace MoltenCore.Logic
{
    public class MyRequestCenterLogic : BaseEntityLogic<MyRequestCenter>
    {
        public MyRequestCenterLogic(Type type) : base(type) { }
    }
}
