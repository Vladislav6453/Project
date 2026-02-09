using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.DB;

public partial class Shift
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Description { get; set; } = null!;
    
    public DbSet<Shift> Shifts { get; set; }
}
