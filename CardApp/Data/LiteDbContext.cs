using LiteDB;
using CardApp.Entities;

namespace CardApp.Data;

public class LiteDbContext : IDisposable
{
    private readonly LiteDatabase _db;

    public LiteDbContext(string connectionString)
    {
        _db = new LiteDatabase(connectionString);
        Configure();
    }

    public ILiteCollection<Card> Cards => _db.GetCollection<Card>("cards");
    public ILiteCollection<PurchaseTransaction> Purchases => _db.GetCollection<PurchaseTransaction>("purchases");

    private void Configure()
    {
        Cards.EnsureIndex(x => x.Id, true);
        Cards.EnsureIndex(x => x.CardNumber, true);

        Purchases.EnsureIndex(x => x.Id, true);
        Purchases.EnsureIndex(x => x.CardId);
        Purchases.EnsureIndex(x => x.TransactionDate);
    }

    public void Dispose()
    {
        // TODO release managed resources here
    }
}