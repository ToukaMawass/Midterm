using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UMS.DAL.Data;
using UMS.DAL.Repositories;
using UMS.BLL.Services;
using UMS.BLL.Mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

builder.Services.AddAutoMapper(
    _ => { },
    typeof(MappingProfile).Assembly);

builder.Services.AddScoped<
    IRegistrationRepository,
    RegistrationRepository>();

builder.Services.AddScoped<
    IRegistrationService,
    RegistrationService>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();