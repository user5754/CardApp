namespace CardApp.Entities;

public class Card
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // 16-digit numeric string, must be unique
    public string CardNumber { get; set; } = null!;

    // USD, positive, rounded to 2 decimals
    public decimal CreditLimit { get; set; }

    public List<PurchaseTransaction> Purchases { get; set; } = [];
}
