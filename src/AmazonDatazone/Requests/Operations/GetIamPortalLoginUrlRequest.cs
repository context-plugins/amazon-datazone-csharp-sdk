namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the GetIamPortalLoginUrl operation.
/// </summary>
public sealed record GetIamPortalLoginUrlRequest
{
    /// <summary>
    /// the ID of the Amazon DataZone domain the data portal of which you want to get.
    /// </summary>
    public required string DomainIdentifier { get; init; }
}
