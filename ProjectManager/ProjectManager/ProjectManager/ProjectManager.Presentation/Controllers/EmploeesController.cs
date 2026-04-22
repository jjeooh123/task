using Microsoft.AspNetCore.Mvc;
using ProjectManager.ProjectManager.Application.Services.Interfaces;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.EmployeeDTOs;
using ProjectManager.ProjectManager.Presentation.Mappers;
using System.Net;

namespace ProjectManager.ProjectManager.Presentation.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<ResponseEmployeeDTO>> Search([FromQuery] string name)
        {
            string input = WebUtility.UrlDecode(WebUtility.HtmlDecode(name));
            var result = await _employeeService.SearchEmployeeByNameAsync(input);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<ResponseEmployeeDTO>>> GetEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            var response = employees.Select(x => DTOEmployeeMapper.ToResponseDTO(x));
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseEmployeeDTO>> GetEmployee(int id)
        {
            var employee = await _employeeService.GetEmployeeAsync(id);
            var response = DTOEmployeeMapper.ToResponseDTO(employee);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateEmployee([FromBody] CreateEployeeDTO request)
        {
            var employee = DTOEmployeeMapper.ToDomain(request);
            var employeeId = await _employeeService.CreateEmployeeAsync(employee);
            return Ok(employeeId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] CreateEployeeDTO request)
        {
            var employee = DTOEmployeeMapper.ToDomain(request, id);
            await _employeeService.UpdateEmployeeAsync(employee);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            await _employeeService.DeleteEmployeeAsync(id);
            return Ok();
        }

    }
}
