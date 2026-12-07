using System.ComponentModel;
using System.Net.Http.Headers;
using System.Text.Json.Serialization.Metadata;

using Microsoft.Extensions.Configuration;

using Neurons.Api;

namespace Neurons.Tests;

internal abstract class TestBase : IAsyncDisposable
{
    private static long _nextNumber = 999900000000;
    protected string UniqueId { get; } = Interlocked.Increment(ref _nextNumber).ToString();

    protected HttpClient HttpClient { get; init; }

    protected TestBase()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddUserSecrets<TestBase>(optional: false)  // For local dev
            .Build();

        string odataUrl = $"https://{config["Uat:Url"]}/api/odata/";
        string? apiKey = config["Uat:Key"];

        HttpClient = new HttpClient()
        {
            BaseAddress = new Uri(odataUrl),
            DefaultRequestHeaders =
            {
                Accept = { new MediaTypeWithQualityHeaderValue("application/json") }
            },
            Timeout = TimeSpan.FromSeconds(30)
        };
        HttpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"rest_api_key={apiKey}");
    }

    protected async Task<ConfigurationItem> CreateAsync(ConfigurationItem configurationItem, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configurationItem);

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "businessobject/ci__phones",
            configurationItem,
            ConfigurationItemContext.Default.ConfigurationItem,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        ConfigurationItem? createdItem = await response.Content.ReadFromJsonAsync(ConfigurationItemContext.Default.ConfigurationItem, cancellationToken);
        return createdItem ?? throw new InvalidOperationException("The create response did not contain a configuration item.");
    }

    protected async Task<ServiceRequest> CreateAsync(ServiceRequest serviceRequest, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(serviceRequest);

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "businessobject/servicereqs",
            serviceRequest,
            ServiceRequestContext.Default.ServiceRequest,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        ServiceRequest? sr = await response.Content.ReadFromJsonAsync(ServiceRequestContext.Default.ServiceRequest, cancellationToken);
        return sr ?? throw new InvalidOperationException("The create response did not contain a service request.");
    }

    protected async Task<T> CreateAsync<T>(
        string endpoint,
        T item,
        JsonTypeInfo<T> jsonTypeInfo,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            endpoint,
            item,
            jsonTypeInfo,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        T? createdItem = await response.Content.ReadFromJsonAsync(
            jsonTypeInfo,
            cancellationToken);

        return createdItem ?? throw new InvalidOperationException(
            $"The create response did not contain a {typeof(T).Name}.");
    }


    protected async Task DeleteAsync(BusinessObject businessObject, string recId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recId);

//        string escapedRecId = recId.Replace("'", "''", StringComparison.Ordinal);
        string url = $"businessobject/{businessObject.GetDescription()}('{recId}')";
        using HttpResponseMessage response = await HttpClient.DeleteAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public ValueTask DisposeAsync()
    {
        HttpClient.Dispose();
        return ValueTask.CompletedTask;
    }

    protected enum BusinessObject
    {
        ConfigurationItem,
        [Description("ci__phones")]
        Phone,
        [Description("servicereqs")]
        ServiceRequest
    }
}

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = field?
            .GetCustomAttributes(typeof(DescriptionAttribute), false)
            .SingleOrDefault() as DescriptionAttribute;

        return attribute?.Description ?? value.ToString();
    }
}