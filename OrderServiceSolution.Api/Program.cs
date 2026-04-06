using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderServiceSolution.Api.ExceptionMiddleware;
using OrderServiceSolution.Api.Services;
using OrderServiceSolution.Application.Interceptors;
using OrderServiceSolution.Application.Persistance;
using OrderService = OrderServiceSolution.Api.Services.OrderService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderAppDbContext>(options =>
{
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
	options.AddInterceptors(new AuditInterceptor());
});
builder.Services.AddMassTransit(x =>
{
	x.UsingRabbitMq((_, cfg) =>
	{
		cfg.Host("localhost", "/", h =>
		{
			h.Username("guest");
			h.Password("guest");
		});
	});
});
builder.Services.AddCors(options =>
{
	options.AddPolicy(
	    "AllowAll",
	    policy =>
		{
			policy.AllowAnyOrigin()
				.AllowAnyHeader()
				.AllowAnyMethod();
		});
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.MapControllers();
app.UseMiddleware<ExceptionMiddleware>();

app.Run();