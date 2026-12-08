using System.Collections.Generic;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListRules operation.
/// </summary>
public sealed record ListRulesRequest
{
    /// <summary>
    /// The ID of the domain in which the rules are to be listed.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The target type of the rule.
    /// </summary>
    public required TargetTypeListRules TargetType { get; init; }

    /// <summary>
    /// The target ID of the rule.
    /// </summary>
    public required string TargetIdentifier { get; init; }

    /// <summary>
    /// The type of the rule.
    /// </summary>
    public RuleTypeListRules? RuleType { get; init; }

    /// <summary>
    /// The action of the rule.
    /// </summary>
    public RuleAction? RuleAction { get; init; }

    /// <summary>
    /// The IDs of projects in which rules are to be listed.
    /// </summary>
    public IReadOnlyList<string>? ProjectIds { get; init; }

    /// <summary>
    /// The asset types of the rule.
    /// </summary>
    public IReadOnlyList<string>? AssetTypes { get; init; }

    /// <summary>
    /// The data product of the rule.
    /// </summary>
    public bool? DataProduct { get; init; }

    /// <summary>
    /// Specifies whether to include cascading rules in the results.
    /// </summary>
    public bool? IncludeCascaded { get; init; }

    /// <summary>
    /// The maximum number of rules to return in a single call to ListRules. When the number of rules to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListRules to list the next set of rules.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of rules is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of rules, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListRules to list the next set of rules.
    /// </summary>
    public string? NextToken { get; init; }
}
