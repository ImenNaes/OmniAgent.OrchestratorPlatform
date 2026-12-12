using Microsoft.AspNetCore.Builder;
using OmniAgent.Shared.Middleware;

namespace OmniAgent.Shared.Extensions;
public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}