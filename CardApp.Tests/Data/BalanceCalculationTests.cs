using CardApp.Data;
using CardApp.Entities;
using CardApp.Repositories;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CardApp.Tests.Data;

public class BalanceCalculationTests
{
    private readonly CardRepository _cardRepository;
    private readonly PurchaseRepository  _purchaseRepository;

    public BalanceCalculationTests()
    {
        using var db = new LiteDbContext(":memory:");
        _cardRepository = new CardRepository(db, new Mock<ILogger<CardRepository>>().Object);
        _purchaseRepository = new PurchaseRepository(db, new Mock<ILogger<PurchaseRepository>>().Object);
    }
    
    [Fact]
    public void Available_Balance_Computes_Correctly()
    {
        var card = new Card
        {
            CardNumber = "9999888877776666",
            CreditLimit = 1000m
        };

        _cardRepository.Add(card);

        _purchaseRepository.Add(new PurchaseTransaction
        {
            CardId = card.Id,
            Description = "A",
            TransactionDate = DateTime.UtcNow.Date,
            Amount = 100m
        });

        _purchaseRepository.Add(new PurchaseTransaction
        {
            CardId = card.Id,
            Description = "B",
            TransactionDate = DateTime.UtcNow.Date,
            Amount = 50m
        });     

        var purchases = _purchaseRepository.GetByCardId(card.Id);
        var total = purchases.Sum(p => p.Amount);

        var available = card.CreditLimit - total;

        Assert.Equal(850m, available);
    }
}
