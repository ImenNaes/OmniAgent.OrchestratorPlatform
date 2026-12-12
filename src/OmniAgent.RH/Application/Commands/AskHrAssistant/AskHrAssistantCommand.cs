using MediatR;
using OmniAgent.Shared.Contracts;

public record AskHrAssistantCommand(
    string UserId,
    string Question)
    : IRequest<ChatResponse>;