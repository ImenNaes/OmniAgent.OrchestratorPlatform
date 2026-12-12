using MediatR;

public record GetLeaveBalanceQuery(
    string UserId)
    : IRequest<int>;