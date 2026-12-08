using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record UserPolicyGrantPrincipal
{
    /// <summary>
    /// The user ID of the user policy grant principal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userIdentifier")]
    public string? UserIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allUsersGrantFilter")]
    public IReadOnlyDictionary<string, JsonElement>? AllUsersGrantFilter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserPolicyGrantPrincipal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserIdentifier.ValueEquals(other.UserIdentifier)
            && AllUsersGrantFilter.ValueEquals(other.AllUsersGrantFilter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserIdentifier);
        hash.AddValue(AllUsersGrantFilter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
