using Soenneker.VeritasData.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.VeritasData.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IVeritasDataOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached VeritasData client.</summary>
    ValueTask<VeritasDataOpenApiClient> Get(CancellationToken cancellationToken = default);
}
