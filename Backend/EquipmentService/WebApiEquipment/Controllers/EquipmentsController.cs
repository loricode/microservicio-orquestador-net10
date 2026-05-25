using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApiEquipment.Controllers
{
    [ApiController]
    [Route("api/equipments")]
    public class EquipmentsController(EquipmentService service) : ControllerBase
    {
        private readonly EquipmentService _service = service;

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> Get(Guid employeeId)
        {
            return Ok(await _service.GetAllById(employeeId));
        }
    }
}
