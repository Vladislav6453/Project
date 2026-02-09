using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DB;
using WebApplication1.DTO;

namespace WebApplication1;

[ApiController]
[Route("api/shifts")]
[Authorize]
public class ShiftsController
{
    private readonly WorkShiftsContext _context;
    public ShiftsController(WorkShiftsContext context)
    {
        _context = context;
    }

    [HttpGet("shifts")]
    public async Task<ActionResult<IEnumerable<ShiftDTO>>> GetAllShifts()
    {
        var shifts = await _context.Shifts.Include(e => e.Employee)
            .Select(e => new ShiftDTO
            {
                Id = e.Id,
                EmployeeId = e.EmployeeId,
                Employee = new EmployeeDTO
                {
                    Id = e.Employee.Id
                }
            })
            .ToListAsync();
        return Ok(shifts);
    }
}