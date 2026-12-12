using MediatR;
using OmniAgent.Shared.Contracts;

namespace OmniAgent.HR.Application.Commands.AskChat;
public sealed record AskChatCommand(Guid UserId, string Question): IRequest<ChatResponse>;