using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.VeritasData.HttpClients.Abstract;
using Soenneker.VeritasData.OpenApiClientUtil.Abstract;
using Soenneker.VeritasData.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.VeritasData.OpenApiClientUtil;

public sealed class VeritasDataOpenApiClientUtil : IVeritasDataOpenApiClientUtil
{
    private readonly AsyncSingleton<VeritasDataOpenApiClient> _client;

    public VeritasDataOpenApiClientUtil(IVeritasDataOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<VeritasDataOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new VeritasDataOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<VeritasDataOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
