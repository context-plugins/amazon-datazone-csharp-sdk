using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record UpdateSubscriptionTargetOutput
{
    /// <summary>
    /// Identifier of the subscription target that is to be updated.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authorized principals to be updated as part of the UpdateSubscriptionTarget action. Updates are supported in batches of 5 at a time.
    /// </summary>
    [JsonPropertyName("authorizedPrincipals")]
    public required IReadOnlyList<string> AuthorizedPrincipals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a subscription target is to be updated.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the project in which a subscription target is to be updated.
    /// </summary>
    [JsonPropertyName("projectId")]
    public required string ProjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the environment in which a subscription target is to be updated.
    /// </summary>
    [JsonPropertyName("environmentId")]
    public required string EnvironmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon DataZone user who created the subscription target.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon DataZone user who updated the subscription target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The timestamp of when a subscription target was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the subscription target was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The manage access role to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manageAccessRole")]
    public string? ManageAccessRole { get; init; }

    /// <summary>
    /// The applicable asset types to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonPropertyName("applicableAssetTypes")]
    public required IReadOnlyList<string> ApplicableAssetTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The configuration to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonPropertyName("subscriptionTargetConfig")]
    public required IReadOnlyList<SubscriptionTargetForm> SubscriptionTargetConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provider to be updated as part of the UpdateSubscriptionTarget action.
    /// </summary>
    [JsonPropertyName("provider")]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Determines the subscription grant creation mode for this target, defining if grants are auto-created upon subscription approval or managed manually.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriptionGrantCreationMode")]
    public SubscriptionGrantCreationMode? SubscriptionGrantCreationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateSubscriptionTargetOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && AuthorizedPrincipals.ValueEquals(other.AuthorizedPrincipals)
            && DomainId.ValueEquals(other.DomainId)
            && ProjectId.ValueEquals(other.ProjectId)
            && EnvironmentId.ValueEquals(other.EnvironmentId)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ManageAccessRole.ValueEquals(other.ManageAccessRole)
            && ApplicableAssetTypes.ValueEquals(other.ApplicableAssetTypes)
            && SubscriptionTargetConfig.ValueEquals(other.SubscriptionTargetConfig)
            && Provider.ValueEquals(other.Provider)
            && SubscriptionGrantCreationMode.ValueEquals(other.SubscriptionGrantCreationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(AuthorizedPrincipals);
        hash.AddValue(DomainId);
        hash.AddValue(ProjectId);
        hash.AddValue(EnvironmentId);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ManageAccessRole);
        hash.AddValue(ApplicableAssetTypes);
        hash.AddValue(SubscriptionTargetConfig);
        hash.AddValue(Provider);
        hash.AddValue(SubscriptionGrantCreationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
