using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace MyTarget.Connector;

public static class MyTargetServiceCollectionExtensions
{
    /// <summary>Registers what MyTargetConnector needs: its options and an HTTP client for the target's API.</summary>
    public static IServiceCollection AddMyTargetClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<MyTargetOptions>()
            .Bind(configuration.GetSection(MyTargetOptions.SectionName))
            .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _), "MyTarget:BaseUrl must be an absolute URL")
            .ValidateOnStart();

        services.AddHttpClient<MyTargetClient>((sp, http) =>
        {
            var o = sp.GetRequiredService<IOptions<MyTargetOptions>>().Value;
            http.BaseAddress = new Uri(o.BaseUrl.TrimEnd('/') + "/");
            if (!string.IsNullOrEmpty(o.ApiKey))
            {
                http.DefaultRequestHeaders.Authorization = new("Bearer", o.ApiKey);
            }
        });
        return services;
    }
}
