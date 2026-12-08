using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsEnvironmentsSubscriptionTargetsIdentifierRequest
{
    /// <summary>
    /// The name to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The authorized principals to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizedPrincipals")]
    public IReadOnlyList<string>? AuthorizedPrincipals { get; init; }

    /// <summary>
    /// The applicable asset types to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicableAssetTypes")]
    public IReadOnlyList<string>? ApplicableAssetTypes { get; init; }

    /// <summary>
    /// The configuration to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriptionTargetConfig")]
    public IReadOnlyList<SubscriptionTargetForm>? SubscriptionTargetConfig { get; init; }

    /// <summary>
    /// The manage access role to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manageAccessRole")]
    public string? ManageAccessRole { get; init; }

    /// <summary>
    /// The provider to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// Determines the subscription grant creation mode for this target, defining if grants are auto-created upon subscription approval or managed manually.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriptionGrantCreationMode")]
    public SubscriptionGrantCreationMode? SubscriptionGrantCreationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsEnvironmentsSubscriptionTargetsIdentifierRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && AuthorizedPrincipals.ValueEquals(other.AuthorizedPrincipals)
            && ApplicableAssetTypes.ValueEquals(other.ApplicableAssetTypes)
            && SubscriptionTargetConfig.ValueEquals(other.SubscriptionTargetConfig)
            && ManageAccessRole.ValueEquals(other.ManageAccessRole)
            && Provider.ValueEquals(other.Provider)
            && SubscriptionGrantCreationMode.ValueEquals(other.SubscriptionGrantCreationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(AuthorizedPrincipals);
        hash.AddValue(ApplicableAssetTypes);
        hash.AddValue(SubscriptionTargetConfig);
        hash.AddValue(ManageAccessRole);
        hash.AddValue(Provider);
        hash.AddValue(SubscriptionGrantCreationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
