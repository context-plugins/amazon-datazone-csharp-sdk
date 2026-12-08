using AmazonDatazone.Core;
using AmazonDatazone.Core.Authentication;
using AmazonDatazone.Core.Authentication.ApiKey;

namespace AmazonDatazone;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDatazoneClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DATAZONE_SIGV4"));
    }
}
