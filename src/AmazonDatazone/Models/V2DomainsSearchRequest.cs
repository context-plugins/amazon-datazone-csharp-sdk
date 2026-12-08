using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsSearchRequest
{
    /// <summary>
    /// The identifier of the owning project specified for the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owningProjectIdentifier")]
    public string? OwningProjectIdentifier { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call to Search. When the number of results to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to Search to list the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of results is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of results, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to Search to list the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The scope of the search.
    /// </summary>
    [JsonPropertyName("searchScope")]
    public required SearchScope SearchScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the text for which to search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchText")]
    public string? SearchText { get; init; }

    /// <summary>
    /// The details of the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchIn")]
    public IReadOnlyList<SearchInItem>? SearchIn { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public FilterClause? Filters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort")]
    public SearchSort? Sort { get; init; }

    /// <summary>
    /// Specifies additional attributes for the Search action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAttributes")]
    public IReadOnlyList<AdditionalAttributesV2DomainsSearchRequest>? AdditionalAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsSearchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwningProjectIdentifier.ValueEquals(other.OwningProjectIdentifier)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && SearchScope.ValueEquals(other.SearchScope)
            && SearchText.ValueEquals(other.SearchText)
            && SearchIn.ValueEquals(other.SearchIn)
            && Filters.ValueEquals(other.Filters)
            && Sort.ValueEquals(other.Sort)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwningProjectIdentifier);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(SearchScope);
        hash.AddValue(SearchText);
        hash.AddValue(SearchIn);
        hash.AddValue(Filters);
        hash.AddValue(Sort);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
