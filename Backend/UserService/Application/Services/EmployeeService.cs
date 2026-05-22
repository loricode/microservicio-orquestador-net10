using Application.Interfaces.EmployeeRepository;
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

        public Task<List<EmployeeEntity>> GetAll()
        {
            return _repo.GetAllAsync();
        }
    }
}
