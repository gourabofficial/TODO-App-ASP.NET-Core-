using Microsoft.OpenApi;
using ToDoWebAPI.Data;
using ToDoWebAPI.Repositories;
using ToDoWebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ─────────────────────────────────────
builder.Services.AddControllers();

// ─── Database & Repositories ──────────────────────
builder.Services.AddScoped<DBContext>();
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Todo API",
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
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();