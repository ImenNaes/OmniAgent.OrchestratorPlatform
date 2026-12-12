using Microsoft.EntityFrameworkCore;
using OmniAgent.HR.Application.Abstractions;
using OmniAgent.HR.Application.Abstractions.Repositories;
using OmniAgent.HR.Infrastructure.Clients.Knowledge;
using OmniAgent.HR.Infrastructure.Clients.Knowledge.Configuration;
using OmniAgent.HR.Infrastructure.Persistence;
using OmniAgent.HR.Infrastructure.Persistence.Repositories;

namespace OmniAgent.HR.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HrDbContext>(
            options =>
                options.UseSqlServer(
                    configuration.GetSection("HrDatabase:ConnectionString").Value!));
        services.Configure<KnowledgeOptions>(
            configuration.GetSection(
            KnowledgeOptions.SectionName));

        services.AddHttpClient<
            IKnowledgeClient,
            KnowledgeClient>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        return services;
    }
}
