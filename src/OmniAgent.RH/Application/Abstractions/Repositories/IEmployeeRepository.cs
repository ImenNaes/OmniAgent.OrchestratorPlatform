
using OmniAgent.HR.Domain.Employees;

namespace OmniAgent.HR.Application.Abstractions.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken ct);
}