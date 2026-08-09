using SPTarkov.Server.Core.Models.Spt.Mod;

namespace ColoredTracers;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.szonszczyk.coloredtracers";
    public string Name { get; init; } = "ColoredTracers";
    public string Author { get; init; } = "Szonszczyk";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("3.0.1");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.2");
    public List<string>? Incompatibilities { get; init; } = [];
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = [];
    public string? Url { get; init; } = "https://github.com/Szonszczyk/ColoredTracers-csharp";
    public string? License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;
}