using System;
using System.Collections.Generic;
using System.Text;
using Domain.DTOs;
using Domain.Entities;

namespace Application.Interfaces.EquipmentRepository
{
    public interface IEquipmentRepository
    {
        Task<List<EquipmentDto>> GetByEmployeeIdAsync(Guid id);
        Task AddAsync(EquipmentEntity employee);
    }
}
