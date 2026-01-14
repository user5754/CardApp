using CardApp.Data;
using CardApp.Entities;
using CardApp.Repositories;
using CardApp.Dtos;
using CardApp.Endpoints.Filters;
using CardApp.Mappers;
using CardApp.Services;

namespace CardApp.Endpoints;

public static class PurchasesEndpoints
{
    public static void MapPurchaseEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/purchases", (CreatePurchaseRequest request, ICardRepository cardsRepo, IPurchaseRepository purchasesRepo) =>
            {
                var card = cardsRepo.GetByCardNumber(request.CardNumber);
                if (card is null)
                    return Results.NotFound("Card not found.");

                var roundedAmount = Math.Round(request.Amount, 2);

                var purchase = new PurchaseTransaction
                {
                    CardId = card.Id,
                    Description = request.Description,
                    TransactionDate = request.TransactionDate.Date,
                    Amount = roundedAmount
                };

                purchasesRepo.Add(purchase);

                return Results.Created($"/purchases/{purchase.Id}", new { purchase.Id });
            }).AddEndpointFilter<ValidateModelFilter<CreatePurchaseRequest>>();

        app.MapGet("/purchases/{cardNumber}", (
            string cardNumber,
            IPurchaseRepository purchasesRepo,
            ICardRepository cardsRepo) =>
        {
            var card = cardsRepo.GetByCardNumber(cardNumber);
            if (card is null)
                return Results.NotFound("Associated card not found.");
            
            var results = purchasesRepo
                .GetByCardId(card.Id)
                .Select(PurchaseMapper.Map)
                .ToList();

            return Results.Ok(results);
        });

        app.MapGet("/purchases/{id:guid}", async (Guid id,
            string? country,
            ICardRepository cardsRepo,
            IPurchaseRepository purchasesRepo,
            ICurrencyConversionService currencyConversionService) =>
        {
            var purchase = purchasesRepo.GetById(id);
            if (purchase is null)
                return Results.NotFound("Purchase not found.");

            var card = cardsRepo.GetById(purchase.CardId);
            if (card is null)
                return Results.NotFound("Associated card not found.");

            decimal? rate = null;
            decimal? convertedAmount = null;
            string? currencyUsed = null;

            if (country is not null)
            {
                try
                {
                    (rate, convertedAmount, currencyUsed) =
                        await currencyConversionService.ConvertFromUsdAsync(purchase.Amount, purchase.TransactionDate,
                            country);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }

            var response = new PurchaseConvertedResponse
            {
                Id = purchase.Id,
                Description = purchase.Description,
                TransactionDate = purchase.TransactionDate,
                OriginalAmountUsd = purchase.Amount,
                TargetCurrency = currencyUsed ?? "USD",
                ExchangeRateUsed = rate,
                ConvertedAmount = convertedAmount
            };

            return Results.Ok(response);
        });
    }
}
