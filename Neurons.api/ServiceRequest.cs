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

[JsonSerializable(typeof(ServiceRequestCollection))]
[JsonSerializable(typeof(ServiceRequest))]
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
}