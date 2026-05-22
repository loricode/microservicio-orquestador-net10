using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class EmployeeEntity
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Position {  get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }

    }
}
