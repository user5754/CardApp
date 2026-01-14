namespace CardApp.Dtos;

public class PurchaseConvertedResponse
{
    public Guid Id { get; init; }
    public string Description { get; init; } = null!;
    public DateTime TransactionDate { get; init; }
    public decimal OriginalAmountUsd { get; init; }
    public string TargetCurrency { get; init; } = null!;
    public decimal? ExchangeRateUsed { get; init; }
    public decimal? ConvertedAmount { get; init; }
}
