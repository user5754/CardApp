using CardApp.Entities;

namespace CardApp.Repositories;

public interface IPurchaseRepository
{
    PurchaseTransaction Add(PurchaseTransaction purchase);
    PurchaseTransaction? GetById(Guid id);
    IEnumerable<PurchaseTransaction> GetByCardId(Guid cardId);
}