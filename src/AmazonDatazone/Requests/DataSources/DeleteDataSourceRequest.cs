namespace AmazonDatazone.Requests.DataSources;

/// <summary>
/// The inputs of the DeleteDataSource operation.
/// </summary>
public sealed record DeleteDataSourceRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the data source is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the data source that is deleted.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }

    /// <summary>
    /// Specifies that the granted permissions are retained in case of a self-subscribe functionality failure for a data source.
    /// </summary>
    public bool? RetainPermissionsOnRevokeFailure { get; init; }
}
