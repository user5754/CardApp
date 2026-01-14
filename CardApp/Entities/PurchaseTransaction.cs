using System.ComponentModel.DataAnnotations;

namespace CardApp.Entities;

public class PurchaseTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CardId { get; set; }

    [MaxLength(50)]
    public string Description { get; set; } = null!;

    public DateTime TransactionDate { get; set; }

    // USD, positive, rounded to 2 decimals
    public decimal Amount { get; set; }
}