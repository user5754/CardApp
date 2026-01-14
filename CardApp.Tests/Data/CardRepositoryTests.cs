using CardApp.Data;
using CardApp.Entities;
using CardApp.Repositories;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CardApp.Tests.Data;

public class CardRepositoryTests
{
    private readonly CardRepository _cardRepository;
    
    public CardRepositoryTests()
    {
        using var db = new LiteDbContext(":memory:");
        _cardRepository = new CardRepository(db, new Mock<ILogger<CardRepository>>().Object);
    }
    
    [Fact]
    public void Can_Insert_And_Retrieve_Card()
    {
        var card = new Card
        {
            CardNumber = "1234567890123456",
            CreditLimit = 500m
        };

        _cardRepository.Add(card);

        var loaded = _cardRepository.GetById(card.Id);

        Assert.NotNull(loaded);
        Assert.Equal("1234567890123456", loaded!.CardNumber);
        Assert.Equal(500m, loaded.CreditLimit);
    }
}
