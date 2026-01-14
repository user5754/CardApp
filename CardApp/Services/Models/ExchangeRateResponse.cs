namespace CardApp.Services.Models;

public class ExchangeRateResponse
{
    public required List<ExchangeRateItem> Data { get; init; }
}