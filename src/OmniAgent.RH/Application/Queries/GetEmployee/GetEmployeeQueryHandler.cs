using MediatR;

using OmniAgent.HR.Application.Abstractions.Repositories;

namespace OmniAgent.HR.Application.Queries.GetEmployee;
public sealed class GetEmployeeQueryHandler: IRequestHandler<GetEmployeeQuery, EmployeeDto?>
{
    private readonly IEmployeeRepository _repository;
    public GetEmployeeQueryHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<EmployeeDto?> Handle(GetEmployeeQuery request, CancellationToken ct)
    {
        var employee = await _repository.GetByIdAsync(request.EmployeeId, ct);
        if (employee is null)
            return null;

        return new EmployeeDto
        {
            Id = employee.Id,
            Email = employee.Email,
            LeaveBalance = employee.LeaveBalance
        };
    }
}