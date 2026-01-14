using CardApp.Data;
using CardApp.Entities;
using CardApp.Repositories;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CardApp.Tests.Data;

public class PurchaseRepositoryTests
{
    private readonly CardRepository _cardRepository;
    private readonly PurchaseRepository  _purchaseRepository;
    
    public PurchaseRepositoryTests()
    {
        using var db = new LiteDbContext(":memory:");
        
        _cardRepository = new CardRepository(db, new Mock<ILogger<CardRepository>>().Object);
        _purchaseRepository = new PurchaseRepository(db, new Mock<ILogger<PurchaseRepository>>().Object);
    }
    
    [Fact]
    public void Can_Insert_And_Retrieve_Purchase()
    {
        var card = new Card
        {
            CardNumber = "1111222233334444",
            CreditLimit = 1000m
        };

        _cardRepository.Add(card);

        var purchase = new PurchaseTransaction
        {
            CardId = card.Id,
            Description = "Test Purchase",
            TransactionDate = DateTime.UtcNow.Date,
            Amount = 25.50m
        };

        _purchaseRepository.Add(purchase);

        var loaded = _purchaseRepository.GetById(purchase.Id);

        Assert.NotNull(loaded);
        Assert.Equal(25.50m, loaded!.Amount);
        Assert.Equal(card.Id, loaded.CardId);
    }
}
