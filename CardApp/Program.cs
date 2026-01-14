using CardApp.Data;
using CardApp.Endpoints;
using CardApp.Repositories;
using CardApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Just Console logging for now 
builder.Logging.AddConsole();

var dbPath = Path.Combine(AppContext.BaseDirectory, "cards.db");
builder.Services.AddSingleton(new LiteDbContext(dbPath));
builder.Services.AddSingleton<ICardRepository, CardRepository>();
builder.Services.AddSingleton<IPurchaseRepository, PurchaseRepository>();

builder.Services.AddHttpClient<ICurrencyConversionService, TreasuryConversionService>();

var app = builder.Build();

app.MapCardEndpoints();
app.MapPurchaseEndpoints();

app.Run();