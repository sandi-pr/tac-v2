using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class EntityActionResult
    {
        public EntityActionResult(bool refresh = false)
        {
            ForceRefresh = refresh;
        }

        public bool ForceRefresh { get; set; }
    }
}
