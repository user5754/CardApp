using CardApp.Dtos;
using CardApp.Entities;

namespace CardApp.Mappers;

public static class PurchaseMapper
{
    public static PurchaseResponse Map(PurchaseTransaction purchase)
    {
        return new PurchaseResponse
        {
            Id = purchase.Id,
            Description = purchase.Description,
            TransactionDate = purchase.TransactionDate,
            OriginalAmountUsd = purchase.Amount
        };        
    }
}
