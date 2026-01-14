using CardApp.Dtos;
using CardApp.Entities;

namespace CardApp.Mappers;

public static class CardMapper
{
    public static CardResponse Map(Card card)
    {
        return new CardResponse
        {
            CardNumber = card.CardNumber,
            CreditLimit = card.CreditLimit
        };
    }
}
