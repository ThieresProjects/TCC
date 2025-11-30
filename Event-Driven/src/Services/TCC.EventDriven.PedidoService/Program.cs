// ============================================================
// src/Services/PedidoService/Program.cs
// ============================================================

using Microsoft.EntityFrameworkCore;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.PedidoService.Consumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        //,ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

builder.Services.AddRabbitMQEventBus(
    builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost"
);

builder.Services.AddControllers()
  .AddJsonOptions(options => {
      options.JsonSerializerOptions.ReferenceHandler =
          System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
      options.JsonSerializerOptions.MaxDepth = 64;
  });


builder.Services.AddHostedService<StockReservedConsumer>();
builder.Services.AddHostedService<StockReservationFailedConsumer>();
builder.Services.AddHostedService<PagamentoApprovedConsumer>();
builder.Services.AddHostedService<PagamentoRejectedConsumer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();