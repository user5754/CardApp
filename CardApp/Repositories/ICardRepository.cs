using CardApp.Entities;

namespace CardApp.Data;

public interface ICardRepository
{
    Card Add(Card card);
    Card? GetById(Guid id);
    Card? GetByCardNumber(string cardNumber);
    void Update(Card card);
}