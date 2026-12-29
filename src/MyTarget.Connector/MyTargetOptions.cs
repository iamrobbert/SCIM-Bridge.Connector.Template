namespace MyTarget.Connector;

/// <summary>Settings for the target system, bound from the "MyTarget" section (MyTarget__BaseUrl etc.).</summary>
public sealed class MyTargetOptions
{
    public const string SectionName = "MyTarget";

    public string BaseUrl { get; set; } = "";

    public string? ApiKey { get; set; }
}
