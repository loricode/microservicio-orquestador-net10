using WebApiOrchestrator.Interfaces;
using WebApiOrchestrator.DTOs;

namespace WebApiOrchestrator.Services
{
    public class EmployeeServiceExternal(HttpClient httpClient) : IEmployeeServiceExternal
    {

        private readonly HttpClient _httpClient = httpClient;

        public async Task<EmployeeDto> GetEmployeeAsync(Guid employeeId)
        {
            return await _httpClient.GetFromJsonAsync<EmployeeDto>(
                $"/api/employees/{employeeId}"
            ) ?? new EmployeeDto();
        }

    }
}
