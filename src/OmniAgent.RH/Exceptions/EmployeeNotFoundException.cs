using OmniAgent.Shared.Exceptions;

namespace OmniAgent.HR.Exceptions;
public sealed class EmployeeNotFoundException : NotFoundException
{
    public EmployeeNotFoundException(Guid id)
        : base($"Employee '{id}' not found.")
    {
    }
}