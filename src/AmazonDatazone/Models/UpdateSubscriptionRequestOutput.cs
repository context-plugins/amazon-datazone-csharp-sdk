using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record UpdateSubscriptionRequestOutput
{
    /// <summary>
    /// The identifier of the subscription request that is to be updated.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon DataZone user who created the subscription request.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon DataZone user who updated the subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a subscription request is to be updated.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the subscription request.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusRejectSubscriptionRequestOutput Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the subscription request was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the subscription request was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The reason for the UpdateSubscriptionRequest action.
    /// </summary>
    [JsonPropertyName("requestReason")]
    public required string RequestReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subscribed principals of the subscription request.
    /// </summary>
    [JsonPropertyName("subscribedPrincipals")]
    public required IReadOnlyList<SubscribedPrincipal> SubscribedPrincipals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subscribed listings of the subscription request.
    /// </summary>
    [JsonPropertyName("subscribedListings")]
    public required IReadOnlyList<SubscribedListing> SubscribedListings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Amazon DataZone user who reviews the subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviewerId")]
    public string? ReviewerId { get; init; }

    /// <summary>
    /// The decision comment of the UpdateSubscriptionRequest action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decisionComment")]
    public string? DecisionComment { get; init; }

    /// <summary>
    /// The ID of the existing subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("existingSubscriptionId")]
    public string? ExistingSubscriptionId { get; init; }

    /// <summary>
    /// Metadata forms included in the subscription request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataForms")]
    public IReadOnlyList<FormOutput>? MetadataForms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateSubscriptionRequestOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && DomainId.ValueEquals(other.DomainId)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && RequestReason.ValueEquals(other.RequestReason)
            && SubscribedPrincipals.ValueEquals(other.SubscribedPrincipals)
            && SubscribedListings.ValueEquals(other.SubscribedListings)
            && ReviewerId.ValueEquals(other.ReviewerId)
            && DecisionComment.ValueEquals(other.DecisionComment)
            && ExistingSubscriptionId.ValueEquals(other.ExistingSubscriptionId)
            && MetadataForms.ValueEquals(other.MetadataForms)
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
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(RequestReason);
        hash.AddValue(SubscribedPrincipals);
        hash.AddValue(SubscribedListings);
        hash.AddValue(ReviewerId);
        hash.AddValue(DecisionComment);
        hash.AddValue(ExistingSubscriptionId);
        hash.AddValue(MetadataForms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
