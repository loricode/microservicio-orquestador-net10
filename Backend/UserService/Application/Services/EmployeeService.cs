using Application.Interfaces.EmployeeRepository;
using Domain.DTOs;
using Domain.Entities;

namespace Application.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public Task<EmployeeDto> GetEmployeeAsync(Guid employeeId)
        {
            return _repo.GetEmployeeAsync(employeeId);
        }
    }
}
