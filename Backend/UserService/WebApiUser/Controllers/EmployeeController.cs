using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApiUser.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController(EmployeeService service) : ControllerBase
    {
        private readonly EmployeeService _service = service;

        [HttpGet("{employeeId}")]
        public async Task<IActionResult> Get(Guid employeeId)
        {
            return Ok(await _service.GetEmployeeAsync(employeeId));
        }
    }
}
