using Microsoft.EntityFrameworkCore;
using TaskApp.Data;
using TaskApp.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TaskService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tasks.db"));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();