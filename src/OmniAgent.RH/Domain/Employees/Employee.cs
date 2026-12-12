namespace OmniAgent.HR.Domain.Employees;

public sealed class Employee
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public decimal LeaveBalance { get; private set; }
    public Employee(
        string firstName,
        string lastName,
        string email,
        decimal leaveBalance)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        LeaveBalance = leaveBalance;
    }
}