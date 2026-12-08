namespace AmazonDatazone.Requests.AccountPools;

/// <summary>
/// The inputs of the GetAccountPool operation.
/// </summary>
public sealed record GetAccountPoolRequest
{
    /// <summary>
    /// The ID of the domain in which the account pool lives whose details are to be displayed.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the account pool whose details are to be displayed.
    /// </summary>
    public required string Identifier { get; init; }
}
