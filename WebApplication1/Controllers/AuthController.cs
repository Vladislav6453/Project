using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.DB;
using WebApplication1.DTO;

namespace WebApplication1;

[ApiController]
[Route("api/auth")]
public class AuthController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly WorkShiftsContext _context;

    public AuthController(IConfiguration configuration, WorkShiftsContext context)
    {
        _configuration = configuration;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
    {
        var credential = await _context.Credentials.Include(c => c.Employee).FirstOrDefaultAsync(c => c.Username == loginDto.Username);
        if (credential == null)
        {
            return Unauthorized("Неверный логин или пароль!");
        }
        var employee = credential.Employee;
        if (!employee.IsActive)
        {
            return Unauthorized("Сотрудник не активен!");
        }
        var role = await _context.Roles.Where(r => r.IdCredential == credential.Id).Select(r => r.Rolename).FirstOrDefaultAsync();
        string roleName = role ?? "Employee";
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
            new Claim(ClaimTypes.Name, $"{employee.FirstName} {employee.LastName}"),
            new Claim("firstName", employee.FirstName ?? ""),
            new Claim("lastName", employee.LastName ?? ""),
            new Claim("position", employee.Position ?? ""),
            new Claim(ClaimTypes.Role, roleName),
            new Claim(ClaimValueTypes.Integer32, employee.Id.ToString())
        };
        
        var jwt = new JwtSecurityToken(
            issuer: AuthOptions.ISSUER,
            audience: AuthOptions.AUDIENCE,
            //кладём полезную нагрузку
            claims: claims,
            //устанавливаем время жизни токена 2 минуты
            expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(2)),
            signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));
                    
        string token = new JwtSecurityTokenHandler().WriteToken(jwt);

        return Ok(new
        {
            token,
            expiresIn = 3600
        });
    }

    [HttpGet("profile")]
    [Authorize]
    public IActionResult GetProfile()
    {
        var profile = new
        {
            employee = new
            {
                id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                firstName = User.FindFirstValue("firstName") ?? "",
                lastName = User.FindFirstValue("lastName") ?? "",
                position = User.FindFirstValue("position") ?? "",
            },
            role = User.FindFirstValue(ClaimTypes.Role) ?? "Employee",
        };
        return Ok(profile);
    }
}