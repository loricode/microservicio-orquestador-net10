using WebApiOrchestrator.Interfaces;
using WebApiOrchestrator.DTOs;
using System.Net.Http.Json;

namespace WebApiOrchestrator.Services
{
    public class EmployeeServiceExternal : IEmployeeServiceExternal
    {

        private readonly HttpClient _httpClient;
        public EmployeeServiceExternal(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<EmployeeDto>> GetEmployeesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<EmployeeDto>>(
                "/api/employees"
            ) ?? [];
        }

    }
}
