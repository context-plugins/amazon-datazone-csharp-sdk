using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Rules;

/// <summary>
/// The inputs of the UpdateRule operation.
/// </summary>
public sealed record UpdateRuleRequest
{
    /// <summary>
    /// The ID of the domain in which a rule is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the rule that is to be updated
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsRulesRequestUpdateRule? Body { get; init; }
}
