using CardApp.Data;
using CardApp.Entities;

namespace CardApp.Repositories;

public class CardRepository(LiteDbContext context, ILogger<CardRepository> logger) : ICardRepository
{
    public Card Add(Card card)
    {
        logger.LogInformation("Adding card {CardNumber}", card.CardNumber);
        context.Cards.Insert(card);
        return card;
    }

    public Card? GetById(Guid id)
    {
        return context.Cards.FindById(id);
    }

    public Card? GetByCardNumber(string cardNumber)
    {
        return context.Cards.FindOne(c => c.CardNumber == cardNumber);
    }

    public void Update(Card card)
    {
        context.Cards.Update(card);
    }
}