using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ShipmentService.Data;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    { Title = "ShipmentService", Version = "v1", Description = "Service tạo và tra cứu vận đơn của DeliveryHub." });
});
builder.Services.AddDbContext<ShipmentDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DeliveryHub")));
builder.Services.AddHttpClient("PricingService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:PricingService"] ?? "http://localhost:5001/");
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShipmentDbContext>();
    await db.Database.EnsureCreatedAsync();
    await db.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "Drivers" (
            "Id" uuid PRIMARY KEY, "FullName" varchar(150) NOT NULL, "Phone" varchar(30) NOT NULL,
            "Status" varchar(30) NOT NULL, "VehiclePlate" varchar(30), "CreatedAtUtc" timestamptz NOT NULL);
        CREATE TABLE IF NOT EXISTS "Assignments" (
            "Id" uuid PRIMARY KEY, "TrackingCode" varchar(40) NOT NULL, "DriverId" uuid NOT NULL,
            "Type" varchar(20) NOT NULL, "Status" varchar(30) NOT NULL,
            "CreatedAtUtc" timestamptz NOT NULL, "RespondedAtUtc" timestamptz NULL);
        CREATE TABLE IF NOT EXISTS "TrackingEvents" (
            "Id" uuid PRIMARY KEY, "TrackingCode" varchar(40) NOT NULL, "EventType" varchar(50) NOT NULL,
            "Description" varchar(500) NOT NULL, "LocationText" varchar(255), "OccurredAtUtc" timestamptz NOT NULL);
        CREATE TABLE IF NOT EXISTS "DeliveryProofs" (
            "Id" uuid PRIMARY KEY, "TrackingCode" varchar(40) NOT NULL UNIQUE, "ReceiverName" varchar(150) NOT NULL,
            "Method" varchar(30) NOT NULL, "Note" varchar(500), "SubmittedAtUtc" timestamptz NOT NULL);
        CREATE TABLE IF NOT EXISTS "Incidents" (
            "Id" uuid PRIMARY KEY, "TrackingCode" varchar(40) NOT NULL, "Type" varchar(50) NOT NULL,
            "Description" varchar(500) NOT NULL, "Status" varchar(30) NOT NULL, "CreatedAtUtc" timestamptz NOT NULL);
        CREATE TABLE IF NOT EXISTS "NotificationLogs" (
            "Id" uuid PRIMARY KEY, "TrackingCode" varchar(40) NOT NULL, "Channel" varchar(20) NOT NULL,
            "Recipient" varchar(100) NOT NULL, "Message" varchar(500) NOT NULL,
            "Status" varchar(30) NOT NULL, "CreatedAtUtc" timestamptz NOT NULL);
        CREATE INDEX IF NOT EXISTS "IX_Assignments_TrackingCode" ON "Assignments" ("TrackingCode");
        CREATE INDEX IF NOT EXISTS "IX_TrackingEvents_TrackingCode" ON "TrackingEvents" ("TrackingCode");
        CREATE INDEX IF NOT EXISTS "IX_Incidents_TrackingCode" ON "Incidents" ("TrackingCode");
        """);
}
app.Run();