using Microsoft.AspNetCore.Mvc;
using WebApiOrchestrator.Interfaces;

namespace WebApiOrchestrator.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController(IEmployeeServiceExternal employeeServiceExternal) : ControllerBase
    {
        private readonly IEmployeeServiceExternal _employeeServiceExternal = employeeServiceExternal;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var employees = await _employeeServiceExternal.GetEmployeesAsync();

            return Ok(employees);
        }
    }
}
