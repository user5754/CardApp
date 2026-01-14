namespace CardApp.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateCardRequest
{
    [Required]
    [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number must be a 16-digit numeric string.")]
    public string CardNumber { get; set; } = null!;

    [Range(0.01, double.MaxValue, ErrorMessage = "Credit limit must be a positive amount.")]
    public decimal CreditLimit { get; set; }
}
