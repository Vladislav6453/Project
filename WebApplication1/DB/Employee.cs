using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.DB;

public partial class Employee
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Position { get; set; }

    public DateTime HireDate { get; set; }

    public bool IsActive { get; set; }
    
    public Credential? Credential { get; set; }
    
    public DbSet<Employee> Employees { get; set; } 
}
