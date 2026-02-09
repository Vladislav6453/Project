using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.DB;

public partial class Role
{
    public int Id { get; set; }

    public string Rolename { get; set; } = null!;

    public int IdCredential { get; set; }
    
    public DbSet<Role> Roles { get; set; } 
}
