using System.Text.Json;
using System.Text.Json.Serialization;

namespace Neurons.Api;

[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public record ServiceRequest
{
    public string? RecId { get; init; }

    //"OwnerTeam": "DTS End User Compute",
    public string? OwnerTeam { get; init; }

    [JsonPropertyName("ProfileLink")]
    //    "ProfileLink": "C32B882D38234171BD28CD85EE1DA34E",
    public string? Customer { get; init; }

    [JsonPropertyName("ServiceReqNumber")]
    public int? Ticket { get; init; }

    [JsonPropertyName("SvcReqTmplLink")]
    //"SvcReqTmplLink": "DEE80AB0EEB54FCCAA6EDFFD73A773AA"
    public string? ServiceRequestTemplate { get; init; }

    //public string? Status { get; init; }

}

[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public record ServiceRequestParameter
{
    public string? RecId { get; init; }

    public string? DisplayType { get; init; }

    [JsonPropertyName("ParentLink_RecID")]
    public string? ParentLinkRecId { get; init; }

    public string? ParameterDisplayValue { get; init; }

    public string? ParameterName { get; init; }

    public string? ParameterValue { get; init; }

    [JsonPropertyName("SvcReqTmplParamLink_RecID")]
    public string? ServiceRequestTemplateParameterRecId { get; init; }
}

[JsonSerializable(typeof(ServiceRequestCollection))]
[JsonSerializable(typeof(ServiceRequest))]
[JsonSerializable(typeof(ServiceRequestParameterCollection))]
[JsonSerializable(typeof(ServiceRequestParameter))]
public partial class ServiceRequestContext : JsonSerializerContext { }

public sealed class ServiceRequestCollection
{
    [JsonPropertyName("@odata.context")]
    public string? OdataContext { get; init; }

    [JsonPropertyName("@odata.count")]
    public int? OdataCount { get; init; }

    [JsonPropertyName("value")]
    public List<ServiceRequest>? Value { get; init; }
}

public sealed class ServiceRequestParameterCollection
{
    [JsonPropertyName("@odata.context")]
    public string? OdataContext { get; init; }

    [JsonPropertyName("@odata.count")]
    public int? OdataCount { get; init; }

    [JsonPropertyName("value")]
    public List<ServiceRequestParameter>? Value { get; init; }
}

public sealed class ServiceRequestClient(HttpClient httpClient)
{
    public async Task<ServiceRequestCollection?> GetUnassigned(CancellationToken cancellationToken = default)
    {
        string url = $"businessobject/servicereqs?$filter=Service eq 'DCC Mobile Phone service' and Owner eq '$NULL' and OwnerTeam eq 'DTS End User Compute' and Status ne 'Fulfilled' and Status ne 'Cancelled' and Status ne 'Closed'";

        using HttpResponseMessage response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        string content = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(content))
        {
            return null;
        }

        ServiceRequestCollection? srs = JsonSerializer.Deserialize(content, ServiceRequestContext.Default.ServiceRequestCollection);

        return srs;
    }

    public async Task<ServiceRequestParameterCollection?> GetParametersByParentLinkRecIdAsync(
        string parentLinkRecId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(parentLinkRecId);

        string escapedParentLinkRecId = parentLinkRecId.Replace("'", "''", StringComparison.Ordinal);
        string url = $"businessobject/ServiceReqParams?$filter=ParentLink_RecID eq '{escapedParentLinkRecId}'";

        using HttpResponseMessage response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        string content = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(content))
        {
            return null;
        }

        return JsonSerializer.Deserialize(content, ServiceRequestContext.Default.ServiceRequestParameterCollection);
    }
}