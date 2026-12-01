var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();
app.UseCors();
app.MapGet("/", () => Results.Ok(new
{
    service = "DeliveryHub API Gateway",
    status = "Running",
    routes = new[] { "/api/shipments/*", "/api/pricing/*", "/api/workflow/*" }
}));
app.MapReverseProxy();
app.Run();