using Fintech.MiniWallet.Domain.Interfaces;
using MediatR;

namespace Fintech.MiniWallet.Application.Accounts.Queries.GetBalance;

public class GetBalanceHandler : IRequestHandler<GetBalanceQuery, GetBalanceResponse>
{
    private readonly IAccountRepository _repository;

    public GetBalanceHandler(IAccountRepository accountRepository)
    {
        _repository = accountRepository;
    }

    public async Task<GetBalanceResponse> Handle(GetBalanceQuery request, CancellationToken cancellationToken)
    {
        var account = await _repository.GetByIdAsync(request.AccountId, cancellationToken) ?? throw new InvalidOperationException("Something is wrong with the informed account, try again.");

        return new GetBalanceResponse(account.Id, account.Balance.Amount);
    }
}
