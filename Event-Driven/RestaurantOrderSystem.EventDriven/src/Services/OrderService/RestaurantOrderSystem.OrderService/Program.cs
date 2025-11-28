// ============================================================
// src/Services/OrderService/Program.cs
// ============================================================

using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.OrderService.Consumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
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
builder.Services.AddHostedService<PaymentApprovedConsumer>();
builder.Services.AddHostedService<PaymentRejectedConsumer>();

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