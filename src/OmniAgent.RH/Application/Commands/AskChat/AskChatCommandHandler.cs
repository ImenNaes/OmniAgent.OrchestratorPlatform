using MediatR;
using OmniAgent.HR.Application.Queries.GetEmployee;
using OmniAgent.Shared.Contracts;

namespace OmniAgent.HR.Application.Commands.AskChat;

public sealed class AskChatCommandHandler: IRequestHandler<AskChatCommand, ChatResponse>
{
    private readonly IMediator _mediator;
    public AskChatCommandHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<ChatResponse> Handle(AskChatCommand request, CancellationToken ct)
    {
        var employee = await _mediator.Send(new GetEmployeeQuery(request.UserId), ct);
        var answer =
            employee is null
                ? "Employé introuvable."
                : $"Vous avez {employee.LeaveBalance} jours de congés.";

        return new ChatResponse(
            answer,
            "HR Assistant",
            null);
    }
}