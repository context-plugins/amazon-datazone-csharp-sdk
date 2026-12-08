using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AccountInfo
{
    /// <summary>
    /// The account ID.
    /// </summary>
    [JsonPropertyName("awsAccountId")]
    public required string AwsAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The regions supported for an account within an account pool.
    /// </summary>
    [JsonPropertyName("supportedRegions")]
    public required IReadOnlyList<string> SupportedRegions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountName")]
    public string? AwsAccountName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccountInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsAccountId.ValueEquals(other.AwsAccountId)
            && SupportedRegions.ValueEquals(other.SupportedRegions)
            && AwsAccountName.ValueEquals(other.AwsAccountName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsAccountId);
        hash.AddValue(SupportedRegions);
        hash.AddValue(AwsAccountName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
