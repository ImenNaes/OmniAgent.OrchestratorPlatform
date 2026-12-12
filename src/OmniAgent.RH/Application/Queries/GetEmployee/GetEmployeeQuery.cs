using MediatR;

namespace OmniAgent.HR.Application.Queries.GetEmployee;

public sealed record GetEmployeeQuery(Guid EmployeeId): IRequest<EmployeeDto?>;