namespace AmazonDatazone.Requests.AccountPools;

/// <summary>
/// The inputs of the DeleteAccountPool operation.
/// </summary>
public sealed record DeleteAccountPoolRequest
{
    /// <summary>
    /// The ID of the domain where the account pool is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the account pool to be deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
