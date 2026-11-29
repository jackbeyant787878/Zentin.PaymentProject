using Zentin.Payment.Application;
using Zentin.Payment.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ParamsExtension).Assembly));
builder.Services.AddZentinInfrastructure(builder.Configuration);
builder.Services.AddZentinCors(builder.Configuration);
builder.Services.AddZentinSwagger("Zentin.Merchant.Api");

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