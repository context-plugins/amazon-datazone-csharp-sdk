namespace AmazonDatazone.Requests.DataExportConfiguration;

/// <summary>
/// The inputs of the GetDataExportConfiguration operation.
/// </summary>
public sealed record GetDataExportConfigurationRequest
{
    /// <summary>
    /// The ID of the domain where you want to get the data export configuration details.
    /// </summary>
    public required string DomainIdentifier { get; init; }
}
