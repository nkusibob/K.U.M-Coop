using Business.Cooperative;
using Business.Cooperative.BusinessModel;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Collections.Generic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Cooperative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        // GET: api/<EmployeeController>
     

        // POST api/<EmployeeController>
        [HttpPost]
        [SwaggerResponse(200, "Create", typeof(Employee))]
        public async Task<IActionResult> Post(CreateEmployeeStepCommand cmd)
        {
            await _employeeService.CreateEmployeeWithStepAsync(cmd);
            return Ok();
        }

      
    }
}