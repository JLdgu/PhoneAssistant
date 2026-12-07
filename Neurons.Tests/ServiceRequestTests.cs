using Neurons.Api;

using System.Text.Json;

namespace Neurons.Tests;

internal class ServiceRequestTests : TestBase
{
    [Test]
    internal async Task GetUnassigned_With_no_Unassigned_should_return_null()
    {
        ServiceRequestClient client = new(HttpClient);

        ServiceRequestCollection? serviceRequests = await client.GetUnassigned();

        await Assert.That(serviceRequests).IsNull();
    }

    [Test]
    internal async Task GetUnassigned_With_Unassigned_should_return_SR()
    {
        ServiceRequestClient client = new(HttpClient);
        ServiceRequest? sr = null;


        try
        {
            sr = await CreateAsync(new ServiceRequest
            {

                    //"ProfileLink": "C32B882D38234171BD28CD85EE1DA34E",
                    Customer = "C32B882D38234171BD28CD85EE1DA34E",
                    //"OwnerTeam": "DTS End User Compute",
                    OwnerTeam = "DTS End User Compute",
                    //"SvcReqTmplLink": "DEE80AB0EEB54FCCAA6EDFFD73A773AA"
                    ServiceRequestTemplate = "DEE80AB0EEB54FCCAA6EDFFD73A773AA"
            });
            await Assert.That(sr).IsNotNull();
            await Assert.That(sr.RecId).IsNotNullOrEmpty();


            ServiceRequestCollection? serviceRequests = await client.GetUnassigned();

            await Assert.That(serviceRequests).IsNotNull();
            ServiceRequestCollection collection = serviceRequests ?? throw new InvalidOperationException("The service request response was empty.");
            List<ServiceRequest> requests = collection.Value ?? throw new InvalidOperationException("The service request response did not contain a value collection.");
            await Assert.That(requests.Count).IsEqualTo(1);
            ServiceRequest serviceRequest = requests[0];
            await Assert.That(serviceRequest.RecId).IsNotNullOrEmpty();
            Console.WriteLine("Ticket: " + serviceRequest.Ticket);

        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(sr?.RecId))
            {
                await DeleteAsync(BusinessObject.ServiceRequest, sr.RecId);
            }
        }
    }
}
