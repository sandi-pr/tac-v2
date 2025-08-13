using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Users
{
    public class UserGroupDTO
    {
        public string Name { get; set; }
        public List<string> Roles { get; set; }
    }
}
