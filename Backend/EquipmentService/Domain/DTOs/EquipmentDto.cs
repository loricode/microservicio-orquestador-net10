using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DTOs
{
    public class EquipmentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Serial { get; set; } = string.Empty;

    }
}
