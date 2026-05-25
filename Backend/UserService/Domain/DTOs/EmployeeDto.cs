using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DTOs
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;

    }
}
