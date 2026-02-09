namespace WebApplication1.DTO;

public class LoginResponseDTO
{
    public string Token { get; set; } 
    public int ExpiresIn { get; set; } = 3600;
}