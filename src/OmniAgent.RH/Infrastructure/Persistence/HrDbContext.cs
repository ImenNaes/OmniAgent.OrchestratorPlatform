using Microsoft.EntityFrameworkCore;
using OmniAgent.HR.Domain.Conversations;
using OmniAgent.HR.Domain.Employees;

namespace OmniAgent.HR.Infrastructure.Persistence;
public sealed class HrDbContext: DbContext
{
    public HrDbContext(
        DbContextOptions<HrDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(HrDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}