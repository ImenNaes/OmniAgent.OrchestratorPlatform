//using MediatR;
//using OmniAgent.Contracts;
//using OmniAgent.RH.Application.Interfaces;

//public class AskHrAssistantHandler
//    : IRequestHandler<
//        AskHrAssistantCommand,
//        ChatResponse>
//{
//    private readonly IMediator _mediator;
//    private readonly IOpenAiService _openAi;
//    private readonly IRagService _rag;

//    public AskHrAssistantHandler(
//        IMediator mediator,
//        IOpenAiService openAi,
//        IRagService rag)
//    {
//        _mediator = mediator;
//        _openAi = openAi;
//        _rag = rag;
//    }

//    public async Task<ChatResponse> Handle(
//        AskHrAssistantCommand request,
//        CancellationToken ct)
//    {
//        var balance =
//            await _mediator.Send(
//                new GetLeaveBalanceQuery(
//                    request.UserId),
//                ct);

//        var documents =
//            await _rag.SearchAsync(
//                request.Question);

//        var prompt =
//        $"""
//        Tu es un assistant RH.

//        Question :
//        {request.Question}

//        Solde congés :
//        {balance}

//        Contexte :
//        {documents}
//        """;

//        var answer =
//            await _openAi.GenerateAsync(
//                prompt);

//        return new ChatResponse(
//            answer,
//            "RH");
//    }
//}