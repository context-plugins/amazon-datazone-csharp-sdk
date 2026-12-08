using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.DataExportConfiguration;

/// <summary>
/// The inputs of the PutDataExportConfiguration operation.
/// </summary>
public sealed record PutDataExportConfigurationRequest
{
    /// <summary>
    /// The domain ID for which you want to create data export configuration details.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsDataExportConfigurationRequest? Body { get; init; }
}
