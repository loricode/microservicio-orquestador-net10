using WebApiOrchestrator.DTOs;

namespace WebApiOrchestrator.Interfaces {
public interface IEmployeeServiceExternal
{
    Task<List<EmployeeDto>> GetEmployeesAsync();
}
}