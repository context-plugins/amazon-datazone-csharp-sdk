using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsEnvironmentsSubscriptionTargetsRequest
{
    /// <summary>
    /// The name of the subscription target.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the subscription target.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The configuration of the subscription target.
    /// </summary>
    [JsonPropertyName("subscriptionTargetConfig")]
    public required IReadOnlyList<SubscriptionTargetForm> SubscriptionTargetConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authorized principals of the subscription target.
    /// </summary>
    [JsonPropertyName("authorizedPrincipals")]
    public required IReadOnlyList<string> AuthorizedPrincipals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The manage access role that is used to create the subscription target.
    /// </summary>
    [JsonPropertyName("manageAccessRole")]
    public required string ManageAccessRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The asset types that can be included in the subscription target.
    /// </summary>
    [JsonPropertyName("applicableAssetTypes")]
    public required IReadOnlyList<string> ApplicableAssetTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provider of the subscription target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Determines the subscription grant creation mode for this target, defining if grants are auto-created upon subscription approval or managed manually.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriptionGrantCreationMode")]
    public SubscriptionGrantCreationMode? SubscriptionGrantCreationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsEnvironmentsSubscriptionTargetsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && SubscriptionTargetConfig.ValueEquals(other.SubscriptionTargetConfig)
            && AuthorizedPrincipals.ValueEquals(other.AuthorizedPrincipals)
            && ManageAccessRole.ValueEquals(other.ManageAccessRole)
            && ApplicableAssetTypes.ValueEquals(other.ApplicableAssetTypes)
            && Provider.ValueEquals(other.Provider)
            && ClientToken.ValueEquals(other.ClientToken)
            && SubscriptionGrantCreationMode.ValueEquals(other.SubscriptionGrantCreationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(SubscriptionTargetConfig);
        hash.AddValue(AuthorizedPrincipals);
        hash.AddValue(ManageAccessRole);
        hash.AddValue(ApplicableAssetTypes);
        hash.AddValue(Provider);
        hash.AddValue(ClientToken);
        hash.AddValue(SubscriptionGrantCreationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
