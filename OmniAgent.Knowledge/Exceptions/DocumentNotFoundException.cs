using OmniAgent.Shared.Exceptions;

namespace OmniAgent.Knowledge.Exceptions;
public sealed class DocumentNotFoundException : NotFoundException
{
    public DocumentNotFoundException(string documentName)
        : base($"{documentName} was not found.")
    {
    }
}