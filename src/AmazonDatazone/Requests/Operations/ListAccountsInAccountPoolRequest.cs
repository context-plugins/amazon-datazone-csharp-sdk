namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListAccountsInAccountPool operation.
/// </summary>
public sealed record ListAccountsInAccountPoolRequest
{
    /// <summary>
    /// The ID of the domain in which the accounts in the specified account pool are to be listed.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the account pool whose accounts are to be listed.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// When the number of accounts is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of accounts, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListAccountsInAccountPool to list the next set of accounts.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of accounts to return in a single call to ListAccountsInAccountPool. When the number of accounts to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListAccountsInAccountPool to list the next set of accounts.
    /// </summary>
    public int? MaxResults { get; init; }
}
