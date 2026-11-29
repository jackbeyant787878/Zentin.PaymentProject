using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Scalar.AspNetCore;
using Zentin.Payment.Infrastructure.Middleware;

namespace Zentin.Payment.Infrastructure.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        // Exception handling must be registered first (outermost) so it can catch exceptions thrown by inner middleware and endpoints
        public static IApplicationBuilder UseZentinExceptionHandling(this IApplicationBuilder app)
        {
            ArgumentNullException.ThrowIfNull(app);
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }

        public static IApplicationBuilder UseZentinRequestLogging(this IApplicationBuilder app)
        {
            ArgumentNullException.ThrowIfNull(app);
            return app.UseMiddleware<RequestLoggingMiddleware>();
        }

        public static IApplicationBuilder UseZentinCors(this IApplicationBuilder app)
        {
            ArgumentNullException.ThrowIfNull(app);
            return app.UseCors(CorsServiceCollectionExtensions.PolicyName);
        }

        // Endpoint-mapping extensions operate on IEndpointRouteBuilder (implemented by WebApplication)
        public static IEndpointRouteBuilder UseZentinSwagger(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);
            endpoints.MapOpenApi();
            endpoints.MapScalarApiReference();
            return endpoints;
        }
    }
}
