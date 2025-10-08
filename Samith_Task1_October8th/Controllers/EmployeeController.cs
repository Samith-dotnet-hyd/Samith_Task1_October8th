using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Samith_Task1_October8th.Repository;

namespace Samith_Task1_October8th.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployRepository _employRepository;

        public EmployeeController(IEmployRepository employRepository)
        {
            _employRepository = employRepository;
        }

        [HttpGet("all")]
        public IActionResult GetAllEmployees()
        {
            var Employees = _employRepository.GetAllEmployees();
            if (Employees == null)
            {
                return NotFound();
            }
            return Ok(Employees);
        }

        [HttpGet]
        public IActionResult GetEmployeesById([FromQuery] int id)
        {
            var Employee = _employRepository.GetEmployeeById(id);
            if (Employee == null)
            {
                return NotFound();
            }
            return Ok(Employee);
        }
        [HttpGet("{department}")]

        public IActionResult GetEmployeesByDepartment([FromRoute] string department)
        {
            var Employees = _employRepository.GetEmployeesByDepartment(department);
            if (Employees == null || Employees.Count()== 0)
            {
                return NotFound();
            }
            return Ok(Employees);
        }
        [HttpPost("add")]
        public IActionResult AddEmployee([FromBody] Models.Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _employRepository.AddEmployee(employee);
            return CreatedAtAction(nameof(GetEmployeesById), new { id = employee.Id }, employee);
        }
        [HttpPut("update")]
        public IActionResult UpdateEmployee([FromBody] Models.Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = _employRepository.GetEmployeeById(employee.Id);
            if (existing == null)
            {
                return NotFound();
            }
            _employRepository.UpdateEmployee(employee);
            return NoContent();
        }
        [HttpDelete("delete")]
        public IActionResult DeleteEmployee([FromQuery] int id)
        {
            var existing = _employRepository.GetEmployeeById(id);
            if (existing == null)
            {
                return NotFound();
            }
            _employRepository.DeleteEmployee(id);
            return NoContent();
        }
        [HttpPatch("updateEmail")]
        public IActionResult UpdateEmployeeEmail([FromQuery] int id, [FromQuery] string email)
        {
            var existing = _employRepository.GetEmployeeById(id);
            if (existing == null)
            {
                return NotFound();
            }
            _employRepository.UpdateEmployeeEmail(id, email);
            return NoContent();
        }

    }
}
