using CardApp.Services.Models;

namespace CardApp.Services;

public class TreasuryConversionService : ICurrencyConversionService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TreasuryConversionService> _logger;
    
    private const string BaseUrl = 
        "https://api.fiscaldata.treasury.gov/services/api/fiscal_service/v1/accounting/od/rates_of_exchange";
    private const int MonthsToSearch = -6;
    
    public TreasuryConversionService(HttpClient httpClient, ILogger<TreasuryConversionService> logger)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(BaseUrl);
        _logger = logger;
    }

    public async Task<(decimal rate, decimal convertedAmount, string? currencyUsed)> ConvertFromUsdAsync(
        decimal amountUsd,
        DateTime transactionDate,
        string targetCountry)
    {
        ExchangeRateResponse? response;
        try
        {
            _logger.LogInformation("Getting exchange rates for {targetCountry}", targetCountry);
            response = await _httpClient.GetFromJsonAsync<ExchangeRateResponse>(
                $"?fields=country_currency_desc,exchange_rate,record_date&filter=country:eq:{targetCountry}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting exchange rates for {targetCountry}", targetCountry);
            throw new InvalidOperationException($"Failed to reach FiscalData API for '{targetCountry}'", ex);
        }

        var monthsAgo = transactionDate.AddMonths(MonthsToSearch);

        var matchingRates = response?.Data
            .Where(r =>
                r.RecordDate <= transactionDate &&
                r.RecordDate >= monthsAgo)
            .OrderByDescending(r => r.RecordDate)
            .ToList();

        if (matchingRates?.Count == 0)
        {
            _logger.LogWarning("No exchange rates found for {targetCountry}", targetCountry);
            throw new InvalidOperationException(
                $"No exchange rate found for {targetCountry} within {MonthsToSearch} months of {transactionDate:yyyy-MM-dd}");
        }

        var selected = matchingRates!.First();
        var converted = Math.Round(amountUsd * selected.ExchangeRate, 2);

        return (selected.ExchangeRate, converted, selected.CountryCurrencyDesc);
    }
}
