using Microsoft.EntityFrameworkCore;
using TodoAPI.Database;
using TodoAPI.Services.Implementation;
using TodoAPI.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("TodoList");
builder.Services.AddDbContext<TodoDbContext>(op=> op.UseNpgsql(connString));
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);//forma fácil de corrigir problemas com datas nos objetos

// Add services to the container.
builder.Services.AddScoped<IAnotacaoService, AnotacaoService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
