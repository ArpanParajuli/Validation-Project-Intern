using Microsoft.EntityFrameworkCore;
using validator.Repositories;
using validator.Services;
using validator.UnitOfWork;
using AutoMapper;
// using AutoMapper.Extensions.Microsoft.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);


builder.Services.AddAutoMapper(typeof(StudentMappingProfile).Assembly);

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IStudentService, StudentService>();



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();






if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
