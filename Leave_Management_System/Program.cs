
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using LMS_Leave_Configuration.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ConfigrationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LMS_Leave_ConfigurationConnection")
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
    Service = "LMS_Leave_Configuration",
    Framework = ".NET 10.0",
    Database = "LeaveConfigurationDb",
    Status = "Running"
}));

app.Run();
