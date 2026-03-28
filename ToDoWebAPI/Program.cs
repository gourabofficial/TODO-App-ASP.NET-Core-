using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ─────────────────────────────────────
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ASTEAERP API",
        Version = "v1"
    });
});

// ─── Build ────────────────────────────────────────
var app = builder.Build();

// ─── Middleware ───────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ASTEAERP API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();