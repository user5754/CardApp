using CardApp.Entities;
using CardApp.Mappers;
using Xunit;

namespace CardApp.Tests.Mappers;

public class PurchaseMapperTests
{
    [Fact]
    public void Maps_Purchase_To_ConvertedResponse()
    {
        var purchase = new PurchaseTransaction
        {
            Id = Guid.NewGuid(),
            CardId = Guid.NewGuid(),
            Description = "Test purchase",
            TransactionDate = new DateTime(2024, 12, 1),
            Amount = 100m
        };

        var dto = PurchaseMapper.Map(purchase);

        Assert.Equal(purchase.Id, dto.Id);
        Assert.Equal(purchase.Description, dto.Description);
        Assert.Equal(purchase.TransactionDate, dto.TransactionDate);
        Assert.Equal(100m, dto.OriginalAmountUsd);

    }
}
