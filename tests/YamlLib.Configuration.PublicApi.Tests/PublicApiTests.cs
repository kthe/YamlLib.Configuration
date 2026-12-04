using System.Reflection;
using YamlLib.Configuration;
using Xunit;

namespace YamlLib.Configuration.PublicApi.Tests;

public sealed class PublicApiTests
{
    [Fact]
    public void PublicApiMatchesApprovedSnapshot()
    {
        var actual = GetPublicApi(typeof(YamlConfigurationSource).Assembly);
        var baselinePath = Path.Combine(AppContext.BaseDirectory, "PublicApi.txt");

        if (Environment.GetEnvironmentVariable("UPDATE_PUBLIC_API") == "1")
        {
            var sourcePath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "PublicApi.txt"));
            File.WriteAllText(sourcePath, actual);
            return;
        }

        Assert.Equal(File.ReadAllText(baselinePath).ReplaceLineEndings("\n"), actual);
    }

    private static string GetPublicApi(Assembly assembly)
    {
        var lines = assembly.GetExportedTypes()
            .OrderBy(static type => type.FullName, StringComparer.Ordinal)
            .SelectMany(DescribeType);
        return string.Join('\n', lines) + "\n";
    }

    private static IEnumerable<string> DescribeType(Type type)
    {
        yield return $"type {type}";

        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance |
                                   BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var member in type.GetMembers(flags)
                     .Where(static member => member.MemberType is not MemberTypes.NestedType)
                     .OrderBy(static member => member.MemberType)
                     .ThenBy(static member => member.ToString(), StringComparer.Ordinal))
        {
            yield return $"  {member.MemberType}: {member}";
        }
    }
}
