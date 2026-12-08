using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record NotificationConfig
{
    /// <summary>
    /// The notebook run states that trigger notifications. You can specify up to 7 states, and the ordering of the states is not significant.
    /// </summary>
    [JsonPropertyName("notifyOn")]
    public required IReadOnlyList<NotifyOn> NotifyOn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NotificationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NotifyOn.ValueEquals(other.NotifyOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NotifyOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
