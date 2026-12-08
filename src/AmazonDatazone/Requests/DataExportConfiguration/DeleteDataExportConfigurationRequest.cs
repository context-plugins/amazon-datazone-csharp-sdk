namespace AmazonDatazone.Requests.DataExportConfiguration;

/// <summary>
/// The inputs of the DeleteDataExportConfiguration operation.
/// </summary>
public sealed record DeleteDataExportConfigurationRequest
{
    /// <summary>
    /// The domain ID for which you want to delete the data export configuration.
    /// </summary>
    public required string DomainIdentifier { get; init; }
}
