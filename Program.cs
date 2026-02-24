using Stripe;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// CONFIGURATION DES SERVICES
// =====================================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =====================================================
// CONFIGURATION STRIPE (SECURISEE)
// =====================================================

// On récupère la clé depuis les variables d'environnement Railway
var stripeKey = Environment.GetEnvironmentVariable("STRIPE_LIVE_KEY");

if (string.IsNullOrEmpty(stripeKey))
{
    throw new Exception("La clé Stripe LIVE est manquante dans les variables d'environnement.");
}

// On configure Stripe avec la clé LIVE
StripeConfiguration.ApiKey = stripeKey;

// =====================================================
// BUILD APPLICATION
// =====================================================

var app = builder.Build();

// Swagger uniquement utile en dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();