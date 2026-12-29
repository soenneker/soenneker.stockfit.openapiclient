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
}
