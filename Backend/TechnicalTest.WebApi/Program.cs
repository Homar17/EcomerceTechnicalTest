using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Persistence;
using TechnicalTest.Application.Common.Interfaces;
using TechnicalTest.Infrastructure.Services;
using FluentValidation;
using TechnicalTest.Application.Common.Behaviors;
using TechnicalTest.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); 
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen(); 

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

builder.Services.AddScoped<IApplicationDbContext>(provider => 
    provider.GetRequiredService<ApplicationDbContext>());

builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddValidatorsFromAssembly(typeof(TechnicalTest.Application.Orders.Commands.CreateOrder.CreateOrderCommand).Assembly);

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(TechnicalTest.Application.Orders.Commands.CreateOrder.CreateOrderCommand).Assembly);
    cfg.AddOpenBehavior(typeof(ValidatorBehavior<,>));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});
var app = builder.Build();

app.UseCors("AllowAll");
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();