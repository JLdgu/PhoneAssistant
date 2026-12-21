using Neurons.Api;

using System.Text.Json.Serialization.Metadata;

namespace Neurons.Tests.Infrastructure;

internal static class TestHelper
{
    private const string ConfigurationItemEndpoint = "businessobject/ci__phones";
    private const string ServiceRequestEndpoint = "businessobject/servicereqs";
    private const string ServiceRequestParameterEndpoint = "businessobject/ServiceReqParams";

    internal static async Task<T> CreateAsync<T>(
        HttpClient httpClient,
        string endpoint,
        T item,
        JsonTypeInfo<T> jsonTypeInfo,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(jsonTypeInfo);

        using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
            endpoint,
            item,
            jsonTypeInfo,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        T? createdItem = await response.Content.ReadFromJsonAsync(jsonTypeInfo, cancellationToken);
        return createdItem ?? throw new InvalidOperationException($"The create response did not contain a {typeof(T).Name}.");
    }

    internal static Task<ConfigurationItem> CreateConfigurationItemAsync(
        HttpClient httpClient,
        ConfigurationItem configurationItem,
        CancellationToken cancellationToken = default)
    {
        return CreateAsync(
            httpClient,
            ConfigurationItemEndpoint,
            configurationItem,
            ConfigurationItemContext.Default.ConfigurationItem,
            cancellationToken);
    }

    internal static Task<ServiceRequest> CreateServiceRequestAsync(
        HttpClient httpClient,
        ServiceRequest serviceRequest,
        CancellationToken cancellationToken = default)
    {
        return CreateAsync(
            httpClient,
            ServiceRequestEndpoint,
            serviceRequest,
            ServiceRequestContext.Default.ServiceRequest,
            cancellationToken);
    }

    internal static Task<ServiceRequestParameter> CreateServiceRequestParameterAsync(
        HttpClient httpClient,
        ServiceRequestParameter parameter,
        CancellationToken cancellationToken = default)
    {
        return CreateAsync(
            httpClient,
            ServiceRequestParameterEndpoint,
            parameter,
            ServiceRequestContext.Default.ServiceRequestParameter,
            cancellationToken);
    }

    internal static async Task DeleteAsync(
        HttpClient httpClient,
        string endpoint,
        string recId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recId);

        string escapedRecId = recId.Replace("'", "''", StringComparison.Ordinal);
        string url = $"{endpoint}('{escapedRecId}')";

        using HttpResponseMessage response = await httpClient.DeleteAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    internal static Task DeleteConfigurationItemAsync(
        HttpClient httpClient,
        string recId,
        CancellationToken cancellationToken = default)
    {
        return DeleteAsync(httpClient, ConfigurationItemEndpoint, recId, cancellationToken);
    }

    internal static Task DeleteServiceRequestAsync(
        HttpClient httpClient,
        string recId,
        CancellationToken cancellationToken = default)
    {
        return DeleteAsync(httpClient, ServiceRequestEndpoint, recId, cancellationToken);
    }

    internal static Task DeleteServiceRequestParameterAsync(
        HttpClient httpClient,
        string recId,
        CancellationToken cancellationToken = default)
    {
        return DeleteAsync(httpClient, ServiceRequestParameterEndpoint, recId, cancellationToken);
    }
}
