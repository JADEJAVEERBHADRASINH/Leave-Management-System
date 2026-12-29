
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using LMS_LeaveRequest_Management.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<RequestDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LMS_LeaveRequestConnection")
    ));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    Service = "LMS_LeaveRequest_Management",
    Framework = ".NET 10.0",
    Database = "LeaveRequestDb",
    Status = "Running"
}));

app.Run();
