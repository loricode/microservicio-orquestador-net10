using Microsoft.AspNetCore.Mvc;
using WebApiOrchestrator.DTOs;
using WebApiOrchestrator.Interfaces;

namespace WebApiOrchestrator.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController(IEmployeeServiceExternal employeeServiceExternal,
        IEquipmentServiceExternal equipmentServiceExternal
        ) : ControllerBase
    {
        private readonly IEmployeeServiceExternal _employeeServiceExternal = employeeServiceExternal;
        private readonly IEquipmentServiceExternal _equipmentServiceExternal = equipmentServiceExternal;

        [HttpGet("{employeeId}")]
        public async Task<IActionResult> Get(Guid employeeId)
        {
            var employee = await _employeeServiceExternal.GetEmployeeAsync(employeeId);

            var equipments = await _equipmentServiceExternal.GetEquipmentAsync(employee.Id);

            var response = new EmployeeWithEquipmentDto
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Equipments = equipments
            };

            return Ok(response);
        }
    }
}
