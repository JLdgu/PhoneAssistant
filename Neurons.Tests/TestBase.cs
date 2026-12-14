using System.Net.Http.Headers;

using Microsoft.Extensions.Configuration;

using Neurons.Tests.Infrastructure;

namespace Neurons.Tests;

internal abstract class TestBase : IAsyncDisposable
{
    protected string UniqueId { get; } = Guid.NewGuid().ToString("N");

    protected HttpClient HttpClient { get; }

    protected TestBase()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddUserSecrets<TestBase>(optional: false)  // For local dev
            .Build();

        string? apiKey = config["UAT:Key"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Configure UAT:Key in user secrets before running Neurons integration tests.");
        }

        string? tenant = config["UAT:Tenant"];
        if (string.IsNullOrWhiteSpace(tenant))
        {
            throw new InvalidOperationException("Configure UAT:Tenant in user secrets before running Neurons integration tests.");
        }
        string address = $"https://{tenant}/api/odata/businessobject";
        if (!Uri.TryCreate(address, UriKind.Absolute, out Uri? baseAddress))
        {
            throw new InvalidOperationException("Uat:Url must contain only the UAT host name.");
        }

        HttpClient = new HttpClient()
        {
            BaseAddress = baseAddress,
            DefaultRequestHeaders =
            {
                Accept = { new MediaTypeWithQualityHeaderValue("application/json") }
            },
            Timeout = TimeSpan.FromSeconds(30)
        };
        HttpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"rest_api_key={apiKey}");
    }

    public ValueTask DisposeAsync()
    {
        HttpClient.Dispose();
        return ValueTask.CompletedTask;
    }
}