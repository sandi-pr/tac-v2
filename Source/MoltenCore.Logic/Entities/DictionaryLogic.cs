using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class DictionaryLogic : BaseEntityLogic<Dictionary>
    {
        public DictionaryLogic(Type type) : base(type) { }

        public override void Setup()
        {
            base.Setup();            

        }

       
    }
}
