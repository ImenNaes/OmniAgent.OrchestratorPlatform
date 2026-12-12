//using MediatR;

//namespace OmniAgent.RH.Application.Queries.GetLeaveBalance
//{
//    public class GetLeaveBalanceHandler: IRequestHandler<GetLeaveBalanceQuery, int>
//    {
//        private readonly IHrRepository _repository;

//        public GetLeaveBalanceHandler(
//            IHrRepository repository)
//        {
//            _repository = repository;
//        }

//        public async Task<int> Handle(
//            GetLeaveBalanceQuery request,
//            CancellationToken ct)
//        {
//            return await _repository
//                .GetLeaveBalanceAsync(
//                    request.UserId);
//        }
//    }
//}
