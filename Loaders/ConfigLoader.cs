using ColoredTracers.Helpers;
using ColoredTracers.Interfaces;
using SPTarkov.DI.Annotations;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ColoredTracers.Loaders;

[Injectable(InjectionType.Singleton)]
public class ConfigLoader
{
    public ConfigData Config { get; }

    public ConfigLoader(CustomLogger logger)
    {
        string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
            ?? throw new InvalidOperationException("Unable to determine the mod directory.");
        string configDir = Path.Combine(modFolder, "config");
        string configPath = Path.Combine(configDir, "config.json");
        string defaultConfigPath = Path.Combine(configDir, "defaultConfig.json");

        try
        {
            // Check if config.json exists
            if (!File.Exists(configPath))
            {
                if (File.Exists(defaultConfigPath))
                {
                    logger.Warning($"Config file not found. Copying defaultConfig.json to config.json...");
                    File.Copy(defaultConfigPath, configPath);
                }
                else
                {
                    logger.Error($"Neither config.json nor defaultConfig.json found in {configDir}. Using built-in defaults.");
                    Config = new ConfigData();
                    return;
                }
            }

            // Load config.json
            var config = JsonSerializer.Deserialize<ConfigData>(
                File.ReadAllText(configPath),
                new JsonSerializerOptions
                {
                    AllowTrailingCommas = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                });

            if (config == null)
            {
                logger.Error($"Config file is null. Loading default config.");
                Config = new ConfigData();
                return;
            }

            Config = config;
            //logger.LogWithColor($"[{GetType().Namespace}] Config loaded successfully.", LogTextColor.Green);
        }
        catch (Exception ex)
        {
            logger.Error($"Failed to load config: {ex.Message}");
            Config = new ConfigData();
        }
    }
}
