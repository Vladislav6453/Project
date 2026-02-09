namespace WebApplication1.DTO;

public class EmployeeProfileDto
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Position { get; set; }

    public bool IsActive { get; set; }
}