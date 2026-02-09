namespace WebApplication1.DTO;

public class UpdateEmployeeDto
{
    public string? FirstName { get; set; } 
    public string? LastName { get; set; }
    public string? Position { get; set; }
    public DateTime? HireDate { get; set; }
}