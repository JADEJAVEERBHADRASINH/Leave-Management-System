using Microsoft.EntityFrameworkCore;
using LMS_Identity.Models;
namespace LMS_Identity.Data;

public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
    }
    public DbSet<LMS_Users> LMS_Users => Set<LMS_Users>();
    public DbSet<LMS_RefreshTokens> LMS_RefreshTokens => Set<LMS_RefreshTokens>();
}
