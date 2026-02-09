using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DB;
using WebApplication1.DTO;

namespace WebApplication1;

[ApiController]
[Route("api/employees")]
[Authorize]
public class EmployeesController : Controller
{
    private readonly WorkShiftsContext _context;
    public EmployeesController(WorkShiftsContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _context.Employees.Where(e => e.IsActive).Select(e => new
            {
                e.Id,
                e.FirstName,
                e.LastName,
                e.Position,
                Rolename = _context.Roles
                    .Where(r => _context.Credentials.Any(c => c.EmployeeId == e.Id && c.Id == r.IdCredential))
                    .Select(r => r.Rolename).FirstOrDefault() ?? "Employee",
            }).OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToListAsync();
        return Ok(list);
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound($"Сотрудник не был найден по такому вот ID {id}.");
        }
        return Ok(employee);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.Username) 
           || string.IsNullOrWhiteSpace(dto.Password)
            || string.IsNullOrWhiteSpace(dto.Role))
        {
            return BadRequest("Имя пользователя, пароль, роль напиши, блять!!");
        }

        if (await _context.Credentials.AnyAsync(c => c.Username == dto.Username))
        {
            return BadRequest("Это имя пользователя уже занято! Заново пиши!");
        }

        var employee = new Employee
        {
            FirstName = dto.FirstName ?? "",
            LastName = dto.LastName ?? "",
            Position = dto.Position ?? "",
            HireDate = DateTime.Now,
            IsActive = true
        };

        var credential = new Credential
        {
            EmployeeId = employee.Id,
            Username = dto.Username,
            PasswordHash = dto.Password
        };
        
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        var role = new Role
        {
            IdCredential = credential.Id,
            Rolename = dto.Role
        };
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        var created = new
        {
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.Position,
            Role = dto.Role,
        };
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null || !employee.IsActive)
        {
            return NotFound();
        }
        
        employee.FirstName = dto.FirstName ?? employee.FirstName;
        employee.LastName = dto.LastName ?? employee.LastName;
        employee.Position = dto.Position ?? employee.Position;
        employee.HireDate = dto.HireDate ?? employee.HireDate;
        await _context.SaveChangesAsync();
        return NoContent();
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _context.Employees.Include(e => e.Credential).FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
        {
            return NotFound("Этот сотрудничек не был найден.");
        }
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}