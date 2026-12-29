using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyTarget.Connector;
using ScimBridge;
using ScimBridge.TestKit;

namespace MyTarget.Connector.Tests;

// The SCIM Bridge conformance suite, run against a test instance of MyTarget.
// Skipped until MyTarget__BaseUrl (and MyTarget__ApiKey if needed) is set in the environment.
// The tests create scimtest.* users and scimtest-* groups and delete them afterwards.

internal static class TestTarget
{
    public static void SkipIfNotConfigured() =>
        Assert.SkipWhen(string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("MyTarget__BaseUrl")),
            "Set MyTarget__BaseUrl to run the conformance tests against a test instance.");

    public static MyTargetConnector CreateConnector()
    {
        SkipIfNotConfigured();
        var config = new ConfigurationBuilder().AddEnvironmentVariables().Build();
        var services = new ServiceCollection().AddMyTargetClient(config);
        services.AddTransient<MyTargetConnector>();
        return services.BuildServiceProvider().GetRequiredService<MyTargetConnector>();
    }
}

public class UserConformanceTests : UserConnectorConformanceTests
{
    protected override ValueTask<IUserConnector> CreateUserConnectorAsync() =>
        ValueTask.FromResult<IUserConnector>(TestTarget.CreateConnector());
}

// Delete this class if MyTargetConnector doesn't implement IGroupConnector.
public class GroupConformanceTests : GroupConnectorConformanceTests
{
    protected override ValueTask<(IUserConnector Users, IGroupConnector Groups)> CreateConnectorsAsync()
    {
        var connector = TestTarget.CreateConnector();
        return ValueTask.FromResult<(IUserConnector, IGroupConnector)>((connector, connector));
    }
}

public class EntraConformanceTests : EntraProvisioningConformanceTests
{
    protected override void SkipIfUnavailable() => TestTarget.SkipIfNotConfigured();

    protected override void AddConnector(IScimBridgeBuilder builder, IConfiguration configuration)
    {
        builder.Services.AddMyTargetClient(configuration);
        builder.AddConnector<MyTargetConnector>();
    }
}
