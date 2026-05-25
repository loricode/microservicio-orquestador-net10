using WebApiOrchestrator.Interfaces;
using WebApiOrchestrator.DTOs;

namespace WebApiOrchestrator.Services
{
    public class EquipmentServiceExternal(HttpClient httpClient) : IEquipmentServiceExternal
    {

        private readonly HttpClient _httpClient = httpClient;

        public async Task<List<EquipmentDto>> GetEquipmentAsync(Guid employeeId)
        {
            return await _httpClient.GetFromJsonAsync<List<EquipmentDto>>(
                $"/api/equipments/employee/{employeeId}"
            ) ?? [];
        }

    }
}
