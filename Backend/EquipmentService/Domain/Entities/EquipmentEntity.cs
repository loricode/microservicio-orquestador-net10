using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class EquipmentEntity
    {

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Serial {  get; set; } = string.Empty;
        public bool Assigned { get; set; }
        public Guid EmployeeId { get; set; }

    }
}
