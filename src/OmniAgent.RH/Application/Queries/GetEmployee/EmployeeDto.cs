namespace OmniAgent.HR.Application.Queries.GetEmployee;

public sealed class EmployeeDto
{
    public Guid Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public decimal LeaveBalance { get; init; }
}