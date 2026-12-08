namespace AmazonDatazone.Requests.Rules;

/// <summary>
/// The inputs of the DeleteRule operation.
/// </summary>
public sealed record DeleteRuleRequest
{
    /// <summary>
    /// The ID of the domain that where the rule is to be deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the rule that is to be deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
