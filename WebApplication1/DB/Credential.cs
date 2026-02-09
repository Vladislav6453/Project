using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.DB;

public partial class Credential
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;
    
    public DbSet<Credential> Credentials { get; set; }
    
    public Employee? Employee { get; set; }
    
    public Role? Role { get; set; }
}
