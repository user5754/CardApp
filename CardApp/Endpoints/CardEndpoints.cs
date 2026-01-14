using CardApp.Data;
using CardApp.Dtos;
using CardApp.Endpoints.Filters;
using CardApp.Entities;
using CardApp.Mappers;
using CardApp.Repositories;
using CardApp.Services;

namespace CardApp.Endpoints;

public static class CardsEndpoints
{
    private const string DefaultCurrency = "USD";
    public static void MapCardEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/cards", (CreateCardRequest request, ICardRepository cardsRepo) =>
        {
            if (string.IsNullOrWhiteSpace(request.CardNumber) || request.CardNumber.Length != 16 ||
                !request.CardNumber.All(char.IsDigit))
                return Results.BadRequest("Card number must be a 16-digit numeric string.");

            if (request.CreditLimit <= 0)
                return Results.BadRequest("Credit limit must be a positive amount.");

            var roundedLimit = Math.Round(request.CreditLimit, 2);

            if (cardsRepo.GetByCardNumber(request.CardNumber) is not null)
                return Results.Conflict("Card number must be unique.");

            var card = new Card
            {
                CardNumber = request.CardNumber,
                CreditLimit = roundedLimit
            };

            cardsRepo.Add(card);

            return Results.Created($"/cards/{card.CardNumber}", CardMapper.Map(card));
        }).AddEndpointFilter<ValidateModelFilter<CreateCardRequest>>();

        app.MapGet("/cards/{cardNumber}/balance", async (
            string cardNumber,
            string? country,
            ICardRepository cardsRepo,
            IPurchaseRepository purchasesRepo,
            ICurrencyConversionService currencyConversionService) =>
        {
            var card = cardsRepo.GetByCardNumber(cardNumber);
            if (card is null)
                return Results.NotFound("Card not found.");

            var purchases = purchasesRepo.GetByCardId(card.Id).ToList();
            var totalPurchasesUsd = purchases.Sum(p => p.Amount);
            var availableUsd = card.CreditLimit - totalPurchasesUsd;

            decimal? rate = null;
            decimal? convertedAmount = null;
            string? currencyUsed = null;
            
            if (country is not null)
            {
                var conversionDate = DateTime.UtcNow.Date;

                try
                {
                    (rate, convertedAmount, currencyUsed) = await currencyConversionService.ConvertFromUsdAsync(
                        availableUsd,
                        conversionDate,
                        country
                    );
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }

            var response = new CardBalanceResponse
            {
                CardNumber = card.CardNumber,
                CreditLimitUsd = card.CreditLimit,
                TotalPurchasesUsd = totalPurchasesUsd,
                AvailableBalanceUsd = availableUsd,
                CurrencyDesc = currencyUsed ?? DefaultCurrency,
                ExchangeRateUsed = rate,
                AvailableBalanceConverted = convertedAmount
            };

            return Results.Ok(response);
        });
    }
}
