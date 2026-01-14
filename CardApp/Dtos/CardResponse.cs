namespace CardApp.Dtos;

public class CardResponse
{
    public string CardNumber { get; init; } = null!;
    public decimal CreditLimit { get; init; }
}
