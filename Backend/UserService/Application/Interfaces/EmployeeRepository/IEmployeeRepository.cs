using System;
using System.Collections.Generic;
using System.Text;
using Domain.DTOs;
using Domain.Entities;

namespace Application.Interfaces.EmployeeRepository
{
    public interface IEmployeeRepository
    {
        Task<EmployeeDto> GetEmployeeAsync(Guid employeeId);
        Task AddAsync(EmployeeEntity employee);
    }
}
