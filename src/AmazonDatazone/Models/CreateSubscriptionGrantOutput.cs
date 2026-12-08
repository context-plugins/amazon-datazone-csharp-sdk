using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateSubscriptionGrantOutput
{
    /// <summary>
    /// The ID of the subscription grant.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon DataZone user who created the subscription grant.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon DataZone user who updated the subscription grant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription grant is created.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A timestamp of when the subscription grant is created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// A timestamp of when the subscription grant was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The environment ID for which subscription grant is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentId")]
    public string? EnvironmentId { get; init; }

    /// <summary>
    /// The ID of the subscription target for which the subscription grant is created.
    /// </summary>
    [JsonPropertyName("subscriptionTargetId")]
    public required string SubscriptionTargetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("grantedEntity")]
    public required GrantedEntity GrantedEntity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the subscription grant.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonDataZoneSubscriptionGrantsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The assets for which the subscription grant is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assets")]
    public IReadOnlyList<SubscribedAsset>? Assets { get; init; }

    /// <summary>
    /// The identifier of the subscription grant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriptionId")]
    public string? SubscriptionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateSubscriptionGrantOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && DomainId.ValueEquals(other.DomainId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && EnvironmentId.ValueEquals(other.EnvironmentId)
            && SubscriptionTargetId.ValueEquals(other.SubscriptionTargetId)
            && GrantedEntity.ValueEquals(other.GrantedEntity)
            && Status.ValueEquals(other.Status)
            && Assets.ValueEquals(other.Assets)
            && SubscriptionId.ValueEquals(other.SubscriptionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedBy);
        hash.AddValue(DomainId);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(EnvironmentId);
        hash.AddValue(SubscriptionTargetId);
        hash.AddValue(GrantedEntity);
        hash.AddValue(Status);
        hash.AddValue(Assets);
        hash.AddValue(SubscriptionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
