using CardApp.Services;
using Moq;
using Xunit;

namespace CardApp.Tests.Services;

public class CurrencyConversionTests
{
    private readonly Mock<ICurrencyConversionService> _mock = new();
    
    [Fact]
    public async Task Germany_Uses_Mocked_Rate()
    {
        _mock.Setup(s => s.ConvertFromUsdAsync(
                It.IsAny<decimal>(),
                It.IsAny<DateTime>(),
                "Germany"))
            .ReturnsAsync((decimal amount, DateTime _, string _) => 
                ValueFunction(amount));

        var service = _mock.Object;

        var (rate, converted, currencyUsed) = await service.ConvertFromUsdAsync(
            100m,
            DateTime.UtcNow.Date,
            "Germany");

        Assert.Equal(0.9m, rate);
        Assert.Equal(90m, converted);
        Assert.Equal("German - Euro", currencyUsed);
    }

    [Fact]
    public async Task Unsupported_Country_Throws()
    {
        _mock.Setup(s => s.ConvertFromUsdAsync(
                It.IsAny<decimal>(),
                It.IsAny<DateTime>(),
                "Atlantis"))
            .ThrowsAsync(new InvalidOperationException("No exchange rate found for Atlantis..."));

        var service = _mock.Object;

        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await service.ConvertFromUsdAsync(100m, DateTime.UtcNow.Date, "Atlantis");
        });
    }
    
    private static (decimal rate, decimal convertedAmount, string currencyUsed) ValueFunction(decimal amount)
    {
        const decimal rate = 0.9m;
        return (rate, amount * rate, "German - Euro");
    }
}
