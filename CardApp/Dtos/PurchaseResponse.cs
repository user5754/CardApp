namespace CardApp.Dtos;

public class PurchaseResponse
{
    public Guid Id { get; init; }
    public string Description { get; init; } = null!;
    public DateTime TransactionDate { get; init; }
    public decimal OriginalAmountUsd { get; init; }
}