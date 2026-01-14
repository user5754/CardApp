using System.ComponentModel.DataAnnotations;

namespace CardApp.Dtos;

public class CreatePurchaseRequest
{
    [Required] public string CardNumber { get; set; } = null!;

    [Required]
    [StringLength(50, ErrorMessage = "Description must not exceed 50 characters.")]
    public string Description { get; set; } = null!;

    [Required]
    public DateTime TransactionDate { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Purchase amount must be a positive amount.")]
    public decimal Amount { get; set; }
}
