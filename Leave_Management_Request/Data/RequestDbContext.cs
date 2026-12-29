using Microsoft.EntityFrameworkCore;
using LMS_LeaveRequest_Management.Models;
namespace LMS_LeaveRequest_Management.Data;

public class RequestDbContext : DbContext
{
    public RequestDbContext(DbContextOptions<RequestDbContext> options) : base(options)
    {
    }
    public DbSet<LMS_LeaveBalances> LMS_LeaveBalances => Set<LMS_LeaveBalances>();
    public DbSet<LMS_LeaveRequests> LMS_LeaveRequests => Set<LMS_LeaveRequests>();
}
