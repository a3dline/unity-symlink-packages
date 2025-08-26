using System.Text.Json;
using System.Text.Json.Serialization;
using AUnitySymlinkSli.Commands;

namespace AUnitySymlinkSli;

[Serializable]
internal class Configuration
{
    [JsonPropertyName("branch")]
    public string Branch { get; set; }

    [JsonPropertyName("checkout_path")]
    public string CheckoutPath { get; set; }

    [JsonPropertyName("masks")]
    public string[] Masks { get; set; } //TODO - to specific folder only

    [JsonPropertyName("repository")]
    public string Repository { get; set; }

    [JsonPropertyName("unity_project_path")]
    public string UnityProjectPath { get; set; }
}

internal static class Program
{
    private const string DefaultConfigurationPath = "config.json";

    private static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("No configuration provided.");
            return;
        }

        switch (args[0])
        {
            case "template":
                if (args.Length != 2)
                {
                    throw new ArgumentException("Template command requires a path argument.");
                }

                WriteConfigurationTemplate(args[1]);
                break;
            case "update":
                Update(args);
                break;
        }
    }

    private static void Update(string[] args)
    {
        var configurationPath = GetConfigurationPathFromArgs(args);
        var configuration = GetConfiguration(configurationPath);

        var client = new GitClient(configuration.CheckoutPath, configuration.Repository, configuration.Branch);
        client.ShadowClone();
        client.Update(configuration.Masks);

        var destinationPath = Path.Combine(Environment.CurrentDirectory, configuration.UnityProjectPath);
        var sourcePath = client.RepositoryPath;

        
        
        var unitySourcePath = Path.Combine(sourcePath, "Assets/");
        var unityDestinationPath = Path.Combine(destinationPath, "Assets/");
        var sync = new FileSync(unitySourcePath, unityDestinationPath);
        sync.Sync();
    }

    /// <summary>
    ///     -config=path/to/config.json
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static string GetConfigurationPathFromArgs(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i].StartsWith("-config="))
            {
                return args[i].Substring("-config=".Length);
            }
        }

        return DefaultConfigurationPath;
    }

    private static Configuration GetConfiguration(string path)
    {
        var json = File.ReadAllText(path);
        var config = JsonSerializer.Deserialize<Configuration>(json);
        if (config == null)
        {
            throw new ArgumentException("Invalid configuration file.");
        }

        return config;
    }

    private static void WriteConfigurationTemplate(string path)
    {
        var defaultConfig = new Configuration();
        defaultConfig.Branch = "main";
        defaultConfig.CheckoutPath = "Library/repo";
        defaultConfig.Masks = new[] { "Packages/com.unity.package1/", "Packages/com.unity.package2/" };
        defaultConfig.Repository = "https://github.com";
        defaultConfig.UnityProjectPath = "";

        var json = JsonSerializer.Serialize(defaultConfig, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
}