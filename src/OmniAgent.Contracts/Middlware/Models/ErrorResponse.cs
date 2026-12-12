namespace OmniAgent.Shared.Middlware.Models;
public sealed record ErrorResponse(
    int StatusCode,
    string Message,
    string TraceId);