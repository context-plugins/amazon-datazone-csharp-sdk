using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Rules;

/// <summary>
/// The inputs of the CreateRule operation.
/// </summary>
public sealed record CreateRuleRequest
{
    /// <summary>
    /// The ID of the domain where the rule is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsRulesRequest? Body { get; init; }
}
