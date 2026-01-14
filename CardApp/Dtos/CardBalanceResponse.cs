namespace CardApp.Dtos;

public class CardBalanceResponse
{
    public string CardNumber { get; init; } = null!;
    public decimal CreditLimitUsd { get; init; }
    public decimal TotalPurchasesUsd { get; init; }
    public decimal AvailableBalanceUsd { get; init; }
    public string CurrencyDesc { get; init; } = "USD";
    public decimal? ExchangeRateUsed { get; init; }
    public decimal? AvailableBalanceConverted { get; init; }
}


