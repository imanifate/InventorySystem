
using Inventory.Core;
using Inventory.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using StackExchange.Redis;
using Ordere = Inventory.Core.Ordere;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<InventoryDbContext>(opt =>
    opt.UseSqlite("Data Source=inventory.db"));

var options = StackExchange.Redis.ConfigurationOptions.Parse("localhost:6379");
options.AbortOnConnectFail = false;

builder.Services.AddSingleton<IConnectionMultiplexer>(
    StackExchange.Redis.ConnectionMultiplexer.Connect(options));

builder.Services.AddScoped<InventoryService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapPost("/order", async (Ordere order, InventoryService svc) =>
{
    await svc.ProcessOrderAsync(order);
    return Results.Ok("Order accepted!");
});

// Configure the HTTP request pipeline.


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
