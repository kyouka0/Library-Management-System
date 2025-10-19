using Library_Management_System.AppDb;
using Library_Management_System.Models;
using Library_Management_System.Rrpository.ClassRepo;
using Library_Management_System.Rrpository.IRepo;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbcontext>(option=> option.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
builder.Services.AddScoped<IUser, UserRepo>();
builder.Services.AddScoped<IBook, BookRepo>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
