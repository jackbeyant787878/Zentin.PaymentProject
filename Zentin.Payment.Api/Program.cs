using FluentValidation;
using Zentin.Payment.Application;
using Zentin.Payment.Application.Behaviors;
using Zentin.Payment.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(ParamsExtension).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
builder.Services.AddValidatorsFromAssembly(typeof(ParamsExtension).Assembly);
builder.Services.AddScoped<Zentin.Payment.Application.Consumers.PayOrderPaidNotifyConsumer>();
builder.Services.AddScoped<Zentin.Payment.Application.Consumers.MchNotifyDispatchConsumer>();
builder.Services.AddScoped<Zentin.Payment.Application.Consumers.RefundOrderNotifyConsumer>();
builder.Services.AddZentinInfrastructure(builder.Configuration);
builder.Services.AddZentinCors(builder.Configuration);
builder.Services.AddZentinSwagger("Zentin.Payment.Api");

var app = builder.Build();

// Exception handling as the outermost safety net; request logging records method/path/status code/elapsed time
app.UseZentinExceptionHandling();
app.UseZentinRequestLogging();
app.UseZentinCors();

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseZentinSwagger();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
