using Application.Interfaces.EquipmentRepository;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Domain.DTOs;

namespace Persistence.Repository.Equipment
{
    public class EquipmentRepository(AppDbContext context) : IEquipmentRepository
    {

       private readonly AppDbContext _context = context;

        public async Task<List<EquipmentDto>> GetByEmployeeIdAsync(Guid employeeId)
        {
          return await _context.Equipment
                 .Where(e => e.EmployeeId == employeeId)
                 .Select(e => new EquipmentDto
                 {
                     Id = e.Id,
                     Name = e.Name,
                     Serial = e.Serial
                 })
                .ToListAsync();
        }

        public async Task AddAsync(EquipmentEntity equipment)
        {
          await _context.Equipment.AddAsync(equipment);
          await _context.SaveChangesAsync();
        }
    }

}