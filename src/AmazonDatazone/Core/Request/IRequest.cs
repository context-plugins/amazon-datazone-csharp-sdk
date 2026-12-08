using System.Net.Http;

namespace AmazonDatazone.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
