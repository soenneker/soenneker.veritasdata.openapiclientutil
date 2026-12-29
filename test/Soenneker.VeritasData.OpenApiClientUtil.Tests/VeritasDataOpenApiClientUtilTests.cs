using System.Threading.Tasks;
using Soenneker.VeritasData.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.VeritasData.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class VeritasDataOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IVeritasDataOpenApiClientUtil _openapiclientutil;

    public VeritasDataOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IVeritasDataOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.V1.Next["AAPL"].ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/v1/next/AAPL");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
