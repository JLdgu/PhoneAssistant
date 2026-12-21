using Neurons.Api;
using Neurons.Tests.Infrastructure;

namespace Neurons.Tests;

[Category("Neurons")]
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
    [Explicit]
    internal async Task GetUnassigned_With_Unassigned_should_return_SR()
    {
        ServiceRequestClient client = new(HttpClient);
        ServiceRequest? sr = null;
        ServiceRequestParameter? parameter = null;

        try
        {
            sr = await TestHelper.CreateServiceRequestAsync(HttpClient, new ServiceRequest
            {
                    Customer = "C32B882D38234171BD28CD85EE1DA34E", //EUC Test
                    OwnerTeam = "DTS End User Compute",
                    ServiceRequestTemplate = "DEE80AB0EEB54FCCAA6EDFFD73A773AA" // Link to ServiceReqTemplates
            });
            await Assert.That(sr).IsNotNull();
            await Assert.That(sr.RecId).IsNotNullOrEmpty();

            parameter = await TestHelper.CreateServiceRequestParameterAsync(HttpClient, new ServiceRequestParameter
            {
                DisplayType = "list",
                ParentLinkRecId = sr.RecId,
                ParameterDisplayValue = "Order a mobile phone",
                ParameterName = "Request",
                ParameterValue = "Order a mobile phone",
                ServiceRequestTemplateParameterRecId = "07647CAD43154E5F92C3F2CB3AA3699D"
            });
            await Assert.That(parameter.RecId).IsNotNullOrEmpty();

            ServiceRequestCollection? serviceRequests = await client.GetUnassigned();

            await Assert.That(serviceRequests).IsNotNull();
            ServiceRequestCollection collection = serviceRequests ?? throw new InvalidOperationException("The service request response was empty.");
            List<ServiceRequest> requests = collection.Value ?? throw new InvalidOperationException("The service request response did not contain a value collection.");
            ServiceRequest serviceRequest = requests.FirstOrDefault(request => request.RecId == sr.RecId)
                ?? throw new InvalidOperationException("The newly created service request was not returned as unassigned.");
            await Assert.That(serviceRequest.RecId).IsNotNullOrEmpty();

            ServiceRequestParameterCollection? parameters = await client.GetParametersByParentLinkRecIdAsync(sr.RecId!);
            await Assert.That(parameters).IsNotNull();
            ServiceRequestParameter linkedParameter = parameters?.Value?.FirstOrDefault(item => item.RecId == parameter.RecId)
                ?? throw new InvalidOperationException("The newly created service request parameter was not returned for its parent.");
            await Assert.That(linkedParameter.ParentLinkRecId).IsEqualTo(sr.RecId);
            await Assert.That(linkedParameter.ParameterName).IsEqualTo("Request");
            Console.WriteLine("Ticket: " + serviceRequest.Ticket);
        }
        finally
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(parameter?.RecId))
                {
                    await TestHelper.DeleteServiceRequestParameterAsync(HttpClient, parameter.RecId);
                }
            }
            finally
            {
                if (!string.IsNullOrWhiteSpace(sr?.RecId))
                {
                    await TestHelper.DeleteServiceRequestAsync(HttpClient, sr.RecId);
                }
            }
        }
    }
}
