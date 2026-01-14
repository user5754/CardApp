namespace CardApp.Services;

public interface ICurrencyConversionService
{
    Task<(decimal rate, decimal convertedAmount, string? currencyUsed)> ConvertFromUsdAsync(
        decimal amountUsd,
        DateTime transactionDate,
        string targetCurrency);
}
