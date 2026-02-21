using Microsoft.EntityFrameworkCore;
using OrderServiceSolution.Application.Interceptors;
using OrderServiceSolution.Application.Persistance;
using OrderServiceSolution.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.AddInterceptors(new AuditInterceptor());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IOrderService, OrderServiceSolution.Application.Services.OrderService>();
builder.Services.AddAutoMapper(typeof(Program).Assembly);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

// mapper 
// interceptors для полей аудита isDeleted, CreatedAt, UpdatedAt
// валидация входящих данных
// Шаблоны: minimal API, Repository, Unit of Work
// Документация: stylecop.cs
// Тесты: xUnit, Moq
// DDD: Entities, Value Objects, Aggregates, Repositories, Services