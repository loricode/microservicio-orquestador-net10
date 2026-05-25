using Application.Interfaces.EquipmentRepository;
using Domain.DTOs;
using Domain.Entities;

namespace Application.Services
{
    public class EquipmentService(IEquipmentRepository repo)
    {
        private readonly IEquipmentRepository _repo = repo;

        public Task<List<EquipmentDto>> GetAllById(Guid employeeId)
        {
            return _repo.GetByEmployeeIdAsync(employeeId);
        }
    }
}
