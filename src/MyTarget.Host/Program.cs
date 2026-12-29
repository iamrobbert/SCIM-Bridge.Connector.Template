using MyTarget.Connector;
using ScimBridge;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(o =>
{
    o.IncludeScopes = true; // carries the CorrelationId on every line
    o.UseUtcTimestamp = true;
});

builder.Services.AddMyTargetClient(builder.Configuration);
builder.Services
    .AddScimBridge(builder.Configuration)
    .AddConnector<MyTargetConnector>();

return await builder.Build().RunScimBridgeAsync(args);
