using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using YamlLib.Configuration;

namespace YamlLib.Configuration.Benchmarks;

[MemoryDiagnoser]
public class YamlConfigurationBenchmarks
{
    private byte[] input = [];

    [Params(1, 64, 1024)]
    public int ServiceCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var yaml = new StringBuilder();
        yaml.AppendLine("Services:");
        for (var index = 0; index < ServiceCount; index++)
        {
            yaml.Append("  Service-")
                .Append(index.ToString(CultureInfo.InvariantCulture))
                .AppendLine(":");
            yaml.AppendLine("    Name: worker")
                .AppendLine("    Port: 8080")
                .AppendLine("    Enabled: true")
                .AppendLine("    Tags: [api, production]");
        }

        input = Encoding.UTF8.GetBytes(yaml.ToString());
        VerifyFixture();
    }

    /// <summary>Checks every configuration value before provider-load timing starts.</summary>
    /// <exception cref="InvalidOperationException">A loaded fixture value differs from the input.</exception>
    private void VerifyFixture()
    {
        var provider = new YamlConfigurationProvider(new YamlConfigurationSource());
        using var stream = new MemoryStream(input, writable: false);
        provider.Load(stream);

        for (var index = 0; index < ServiceCount; index++)
        {
            var prefix = "Services:Service-" + index.ToString(CultureInfo.InvariantCulture) + ":";
            VerifyText(
                provider,
                prefix + "Name",
                "worker");
            VerifyText(
                provider,
                prefix + "Port",
                "8080");
            VerifyText(
                provider,
                prefix + "Tags:0",
                "api");
            VerifyText(
                provider,
                prefix + "Tags:1",
                "production");

            // Configuration stores booleans as text; verify their value without requiring a casing.
            if (!provider.TryGet(prefix + "Enabled", out var text)
                || !bool.TryParse(text, out var enabled)
                || !enabled)
            {
                throw new InvalidOperationException($"Fixture boolean differs at '{prefix}Enabled'.");
            }
        }
    }

    /// <summary>Checks one string-valued configuration key outside benchmark timing.</summary>
    /// <param name="provider">The provider loaded from the fixture.</param>
    /// <param name="key">The flattened configuration key.</param>
    /// <param name="expected">The exact expected text.</param>
    /// <exception cref="InvalidOperationException">The key is absent or its value differs.</exception>
    private static void VerifyText(
        YamlConfigurationProvider provider,
        string key,
        string expected)
    {
        // Missing or altered values must prevent benchmarking an incomplete provider load.
        if (!provider.TryGet(key, out var actual)
            || !string.Equals(actual, expected, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Fixture text differs at '{key}'.");
        }
    }

    [Benchmark]
    public void LoadProvider()
    {
        var provider = new YamlConfigurationProvider(new YamlConfigurationSource());
        using var stream = new MemoryStream(input, writable: false);
        provider.Load(stream);
    }
}
