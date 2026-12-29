using Microsoft.EntityFrameworkCore;
using LMS_Leave_Configuration.Models;
namespace LMS_Leave_Configuration.Data;

public class ConfigrationDbContext : DbContext 
{
    public DbSet<LMS_Leave_Configuration.Models.LMS_LeaveType> LMS_LeaveType { get; set; } = default!;
    public ConfigrationDbContext(DbContextOptions<ConfigrationDbContext> options) : base(options)
    {
    }
    public DbSet<LMS_CalenderYears> LMS_CalenderYears => Set<LMS_CalenderYears>();
}
