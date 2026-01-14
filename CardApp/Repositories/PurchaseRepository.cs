using CardApp.Data;
using CardApp.Entities;

namespace CardApp.Repositories;

public class PurchaseRepository(LiteDbContext context, ILogger<PurchaseRepository> logger) : IPurchaseRepository
{
    public PurchaseTransaction Add(PurchaseTransaction purchase)
    {
        logger.LogInformation("Adding purchase transaction: {purchase}", purchase);
        context.Purchases.Insert(purchase);
        return purchase;
    }

    public PurchaseTransaction? GetById(Guid id)
    {
        return context.Purchases.FindById(id);
    }

    public IEnumerable<PurchaseTransaction> GetByCardId(Guid cardId)
    {
        return context.Purchases.Find(p => p.CardId == cardId);
    }
}
