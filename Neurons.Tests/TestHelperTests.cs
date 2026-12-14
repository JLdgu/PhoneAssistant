using Neurons.Api;
using Neurons.Tests.Infrastructure;

namespace Neurons.Tests;

[Category("Neurons")]
internal sealed class TestHelperTests : TestBase
{
    [Test]
    [Explicit]
    internal async Task CreateAndDeleteConfigurationItemAsync_UsesUat()
    {
        ConfigurationItem? createdItem = null;
        bool deleted = false;

        try
        {
            createdItem = await TestHelper.CreateConfigurationItemAsync(HttpClient, new ConfigurationItem
            {
                Name = UniqueId,
                AcPurchaseOrderId = "130010227",
                AcPurchaseDate = "2025-09-05",
                AcWarrantyExpiry = "2025-07-22",
                AssetTag = UniqueId,
                CiType = "Phone",
                Description = "Test configuration item",
                Manufacturer = "Apple",
                Model = "iPhone 16E",
                SerialNumber = UniqueId,
                Status = "In Stock",
                SubLocation = "L87 CH",
                Supplier = "EE",
                TelephonyCiType = "SIM Card"
            });

            await Assert.That(createdItem.RecId).IsNotNullOrEmpty();
            await Assert.That(createdItem.Name).IsEqualTo(UniqueId);

            await TestHelper.DeleteConfigurationItemAsync(HttpClient, createdItem.RecId!);
            deleted = true;
        }
        finally
        {
            if (!deleted && !string.IsNullOrWhiteSpace(createdItem?.RecId))
            {
                await TestHelper.DeleteConfigurationItemAsync(HttpClient, createdItem.RecId);
            }
        }
    }

    [Test]
    [Explicit]
    internal async Task CreateAndDeleteServiceRequestAsync_UsesUat()
    {
        ServiceRequest? createdRequest = null;
        bool deleted = false;

        try
        {
            createdRequest = await TestHelper.CreateServiceRequestAsync(HttpClient, new ServiceRequest
            {
                Customer = "C32B882D38234171BD28CD85EE1DA34E",
                OwnerTeam = "DTS End User Compute",
                ServiceRequestTemplate = "DEE80AB0EEB54FCCAA6EDFFD73A773AA"
            });

            await Assert.That(createdRequest.RecId).IsNotNullOrEmpty();

            await TestHelper.DeleteServiceRequestAsync(HttpClient, createdRequest.RecId!);
            deleted = true;
        }
        finally
        {
            if (!deleted && !string.IsNullOrWhiteSpace(createdRequest?.RecId))
            {
                await TestHelper.DeleteServiceRequestAsync(HttpClient, createdRequest.RecId);
            }
        }
    }
}
