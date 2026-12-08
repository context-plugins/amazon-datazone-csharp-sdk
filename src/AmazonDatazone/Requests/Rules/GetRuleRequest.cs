namespace AmazonDatazone.Requests.Rules;

/// <summary>
/// The inputs of the GetRule operation.
/// </summary>
public sealed record GetRuleRequest
{
    /// <summary>
    /// The ID of the domain where the GetRule action is to be invoked.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the rule.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The revision of the rule.
    /// </summary>
    public string? Revision { get; init; }
}
