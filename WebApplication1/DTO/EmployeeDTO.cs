namespace WebApplication1.DTO;

public class EmployeeDTO
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Position { get; set; }

    public DateTime HireDate { get; set; }

    public bool IsActive { get; set; }
}