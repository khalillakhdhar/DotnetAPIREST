var builder = WebApplication.CreateBuilder(args);
// ─── Enregistrement des services ─────────────────────────────
// Active le support des Controllers (obligatoire)
builder.Services.AddControllers();
// Active l'explorateur d'endpoints (requis pour Swagger)
builder.Services.AddEndpointsApiExplorer();
// Active la génération de la documentation Swagger
builder.Services.AddSwaggerGen();
var app = builder.Build();
// ─── Pipeline de traitement des requêtes ──────────────────────
// Active Swagger uniquement en développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Redirige HTTP vers HTTPS
app.UseHttpsRedirection();
// Active l'autorisation (contrôle d'accès)
//app.UseAuthorization();
// Connecte les Controllers aux routes
app.MapControllers();
app.Run();