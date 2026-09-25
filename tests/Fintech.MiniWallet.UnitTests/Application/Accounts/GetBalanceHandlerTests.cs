using Fintech.MiniWallet.Application.Accounts.Queries.GetBalance;
using Fintech.MiniWallet.Domain.Entities;
using Fintech.MiniWallet.Domain.Interfaces;
using Fintech.MiniWallet.Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;

namespace Fintech.MiniWallet.UnitTests.Application.Accounts;

public class GetBalanceHandlerTests
{
    private readonly IAccountRepository _repository;
    private readonly GetBalanceHandler _handler;

    public GetBalanceHandlerTests()
    {
        _repository = Substitute.For<IAccountRepository>();
        _handler = new GetBalanceHandler(_repository);
    }

    [Fact]
    public async Task Should_Get_Account_Balance()
    {
        var account = new Account
        {
            Holder = new AccountHolder
            {
                Name = "Jhon Doe",
                Document = "123"
            }
        };

        account.Deposit(new Money(100m));

        _repository.GetByIdAsync(account.Id, Arg.Any<CancellationToken>()).Returns(account);

        var query = new GetBalanceQuery(account.Id);

        var response = await _handler.Handle(query, CancellationToken.None);
        account.Balance.Amount.Should().Be(response.Amount);
    }

    [Fact]
    public async Task Should_Throw_InvalidOperationException_When_Account_Not_Found()
    {
        var query = new GetBalanceQuery(Guid.Empty);

        await _handler.Invoking(h => h.Handle(query, CancellationToken.None)).Should().ThrowAsync<InvalidOperationException>();
    }
}
