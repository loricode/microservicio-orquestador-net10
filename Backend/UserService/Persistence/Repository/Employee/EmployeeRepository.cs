using Application.Interfaces.EmployeeRepository;
using Domain.DTOs;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repository.Employee
{
    public class EmployeeRepository(AppDbContext context) : IEmployeeRepository
    {

       private readonly AppDbContext _context = context;

        public async Task<EmployeeDto> GetEmployeeAsync(Guid employeeId)
        {

           var result = await _context.Employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                FullName = e.FullName
            })
                .FirstOrDefaultAsync(e => e.Id == employeeId);

            if(result == null) return new EmployeeDto();

            return result;
        }

        public async Task AddAsync(EmployeeEntity employee)
        {
          await _context.Employees.AddAsync(employee);
          await _context.SaveChangesAsync();
        }
    }

}