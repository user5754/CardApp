using CardApp.Entities;
using CardApp.Mappers;
using Xunit;

namespace CardApp.Tests.Mappers;

public class CardMapperTests
{
    [Fact]
    public void Maps_Card_To_CardResponse()
    {
        var card = new Card
        {
            Id = Guid.NewGuid(),
            CardNumber = "1234567890123456",
            CreditLimit = 500m
        };

        var dto = CardMapper.Map(card);
        
        Assert.Equal(card.CardNumber, dto.CardNumber);
        Assert.Equal(card.CreditLimit, dto.CreditLimit);
    }
}
