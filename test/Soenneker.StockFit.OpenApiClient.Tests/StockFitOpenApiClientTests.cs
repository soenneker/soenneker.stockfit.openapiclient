using System.Text.Json;
using Microsoft.Kiota.Serialization.Json;
using Soenneker.StockFit.OpenApiClient.Models;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.StockFit.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class StockFitOpenApiClientTests : HostedUnitTest
{
    public StockFitOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task BuildsProviderRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new StockFitOpenApiClient(adapter);
        var request = client.Api.Company.Details.ToGetRequestInformation(x => x.QueryParameters.Symbol = "AAPL");
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.stockfit.io/v1/api/company/details?symbol=AAPL");
    }

    [Test]
    public async Task RecognizesPendingModels()
    {
        using var pending = JsonDocument.Parse("""{"status":"generating","jobId":"test-job","message":"Queued"}""");
        var node = new JsonParseNode(pending.RootElement);
        var company = node.GetObjectValue(CompanyEconomicModelSuccessResponse.CreateFromDiscriminatorValue);
        var fund = node.GetObjectValue(FundExposureModelSuccessResponse.CreateFromDiscriminatorValue);
        await Assert.That(company?.CompanyEconomicModel202Response?.JobId).IsEqualTo("test-job");
        await Assert.That(fund?.FundExposureModel202Response?.JobId).IsEqualTo("test-job");

        using var ready = JsonDocument.Parse("""{"summary":{}}""");
        var model = new JsonParseNode(ready.RootElement);
        await Assert.That(model.GetObjectValue(CompanyEconomicModelSuccessResponse.CreateFromDiscriminatorValue)?.CompanyEconomicModel200Response).IsNotNull();
        await Assert.That(model.GetObjectValue(FundExposureModelSuccessResponse.CreateFromDiscriminatorValue)?.FundExposureModel200Response).IsNotNull();
    }
}
