using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApiUser.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController(EmployeeService service) : ControllerBase
    {
        private readonly EmployeeService _service = service;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }
    }
}
