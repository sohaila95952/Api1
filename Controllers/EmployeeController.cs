using api1.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();  
            return Ok();
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            var employees= await _context.Employees.ToListAsync();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees(int id )
        {
            var employees = await _context.Employees.FindAsync(id);
            return Ok(employees);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IEnumerable<Employee>>>DeleteEmployees(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateEmployee(int id,Employee e)
        {
            var employee = await _context.Employees.FindAsync(id);
            _context.Employees.Update(employee);
            employee.Name=e.Name;
            employee.Email=e.Email;
            employee.Phone=e.Phone;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
