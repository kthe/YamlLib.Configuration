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
    }

    [Benchmark]
    public void LoadProvider()
    {
        var provider = new YamlConfigurationProvider(new YamlConfigurationSource());
        using var stream = new MemoryStream(input, writable: false);
        provider.Load(stream);
    }
}
