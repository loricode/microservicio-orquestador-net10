using WebApiOrchestrator.DTOs;

namespace WebApiOrchestrator.Interfaces {
  public interface IEquipmentServiceExternal
  {
    Task<List<EquipmentDto>> GetEquipmentAsync(Guid employeeId); 
  }
}