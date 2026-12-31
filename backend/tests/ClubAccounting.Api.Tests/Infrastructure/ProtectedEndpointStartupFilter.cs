using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ClubAccounting.Api.Tests.Infrastructure;

/// <summary>Adds an endpoint with no authorization metadata, so only the fallback policy protects it.</summary>
internal sealed class ProtectedEndpointStartupFilter : IStartupFilter
{
    public const string Path = "/test/protected";

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return app =>
        {
            next(app);

            var endpoints = (IEndpointRouteBuilder)app.Properties["__EndpointRouteBuilder"]!;
            endpoints.MapGet(Path, (HttpContext context) => context.User.Identity!.Name);
        };
    }
}
