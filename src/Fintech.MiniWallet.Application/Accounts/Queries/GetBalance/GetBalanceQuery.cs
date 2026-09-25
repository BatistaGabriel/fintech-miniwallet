using MediatR;

namespace Fintech.MiniWallet.Application.Accounts.Queries.GetBalance;

public record GetBalanceQuery(Guid AccountId) : IRequest<GetBalanceResponse>;