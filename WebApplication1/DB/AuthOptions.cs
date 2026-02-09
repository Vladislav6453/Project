using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace WebApplication1.DB;

public static class AuthOptions
{
    public const string ISSUER = "AvaloniaApi";
    public const string AUDIENCE = "AvaloniaClient";
    public const string KEY = "your-super-secret-key";

    public static SymmetricSecurityKey GetSymmetricSecurityKey()
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
    }
}