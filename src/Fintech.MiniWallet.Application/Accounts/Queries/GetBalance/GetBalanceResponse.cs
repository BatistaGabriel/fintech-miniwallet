namespace Fintech.MiniWallet.Application.Accounts.Queries.GetBalance;

public record GetBalanceResponse(Guid AccountId, decimal Amount);
