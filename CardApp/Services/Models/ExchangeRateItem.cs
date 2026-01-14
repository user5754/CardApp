using System.Text.Json.Serialization;

namespace CardApp.Services.Models;

public class ExchangeRateItem
{
    [JsonPropertyName("country_currency_desc")]
    public required string  CountryCurrencyDesc { get; set; }
    [JsonPropertyName("exchange_rate")]
    public required decimal ExchangeRate { get; set; }
    
    [JsonPropertyName("record_date")]
    public required DateTime RecordDate { get; set; }
}
