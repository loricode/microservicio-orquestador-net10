using System;
using System.Collections.Generic;
using System.Text;

using Domain.Entities;

namespace Application.Interfaces.EmployeeRepository
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeEntity>> GetAllAsync();
        Task AddAsync(EmployeeEntity employee);
    }
}
