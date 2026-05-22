using Application.Interfaces.EmployeeRepository;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Persistence.Repository.Employee
{
    public class EmployeeRepository(AppDbContext context) : IEmployeeRepository
    {

       private readonly AppDbContext _context = context;

        public async Task<List<EmployeeEntity>> GetAllAsync()
        {
          return await _context.Employees.ToListAsync();
        }

        public async Task AddAsync(EmployeeEntity employee)
        {
          await _context.Employees.AddAsync(employee);
          await _context.SaveChangesAsync();
        }
    }

}