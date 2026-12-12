using Microsoft.EntityFrameworkCore;
using OmniAgent.HR.Application.Abstractions.Repositories;
using OmniAgent.HR.Domain.Employees;
using OmniAgent.HR.Exceptions;

namespace OmniAgent.HR.Infrastructure.Persistence.Repositories;

public sealed class EmployeeRepository: IEmployeeRepository
{
    private readonly HrDbContext _db;
    public EmployeeRepository(HrDbContext db)
    {
        _db = db;
    }
    public async Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken ct)
    {
        var employee = await _db.Employees
                       .AsNoTracking()
                       .FirstOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee is null)
            throw new EmployeeNotFoundException(employeeId);

        return employee;
    }
}