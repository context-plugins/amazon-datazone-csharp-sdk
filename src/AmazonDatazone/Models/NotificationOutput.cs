using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record NotificationOutput
{
    /// <summary>
    /// The identifier of the notification.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of a Amazon DataZone domain in which the notification exists.
    /// </summary>
    [JsonPropertyName("domainIdentifier")]
    public required string DomainIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the notification.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeNotificationOutput Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("topic")]
    public required Topic Topic
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The title of the notification.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The message included in the notification.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status included in the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusNotificationOutput? Status { get; init; }

    /// <summary>
    /// The action link included in the notification.
    /// </summary>
    [JsonPropertyName("actionLink")]
    public required string ActionLink
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when a notification was created.
    /// </summary>
    [JsonPropertyName("creationTimestamp")]
    public required string CreationTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the notification was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedTimestamp")]
    public required string LastUpdatedTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The metadata included in the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NotificationOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && DomainIdentifier.ValueEquals(other.DomainIdentifier)
            && Type.ValueEquals(other.Type)
            && Topic.ValueEquals(other.Topic)
            && Title.ValueEquals(other.Title)
            && Message.ValueEquals(other.Message)
            && Status.ValueEquals(other.Status)
            && ActionLink.ValueEquals(other.ActionLink)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && LastUpdatedTimestamp.ValueEquals(other.LastUpdatedTimestamp)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(DomainIdentifier);
        hash.AddValue(Type);
        hash.AddValue(Topic);
        hash.AddValue(Title);
        hash.AddValue(Message);
        hash.AddValue(Status);
        hash.AddValue(ActionLink);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(LastUpdatedTimestamp);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
