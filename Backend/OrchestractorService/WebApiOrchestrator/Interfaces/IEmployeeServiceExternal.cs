using WebApiOrchestrator.DTOs;

namespace WebApiOrchestrator.Interfaces {
public interface IEmployeeServiceExternal
{
    Task<EmployeeDto> GetEmployeeAsync(Guid employeeId);
}
}