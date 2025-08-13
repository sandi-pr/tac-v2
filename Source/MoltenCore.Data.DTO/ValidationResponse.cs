using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class ValidationResponse
    {
        public ValidationResponse() { }

        public ValidationResponse(IEnumerable<string> errors) 
        {
            Errors = errors.ToList();
            if (!Errors.Any()) { Success = true; }
        }
        public string PropertyName { get; set; }
        public Guid PropertyId { get; set; }
        public ValidationResponse(bool success, string error = null) { Success = success; if (error != null) { Errors.Add(error); } }
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
