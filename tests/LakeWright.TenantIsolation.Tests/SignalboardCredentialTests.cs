using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Signalboard;

namespace LakeWright.TenantIsolation.Tests;

/// <summary>
/// On the reference deployment no token is configured, and the sample must reach Databricks as the
/// template's managed identity rather than with an empty pasted token.
/// </summary>
public sealed class SignalboardCredentialTests
{
    [Fact]
    public void Without_a_pasted_token_the_sample_uses_DefaultAzureCredential()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Databricks:WorkspaceUrl"] = "https://adb-1.azuredatabricks.net",
            })
            .Build();

        ConfiguredTokenCredential.Select(configuration).ShouldBeOfType<DefaultAzureCredential>();
    }

    [Fact]
    public void A_pasted_token_is_used_as_given()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Databricks:WorkspaceUrl"] = "https://adb-1.azuredatabricks.net",
                ["Databricks:Token"] = "pasted",
            })
            .Build();

        ConfiguredTokenCredential.Select(configuration).ShouldBeOfType<ConfiguredTokenCredential>();
    }
}
