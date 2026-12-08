using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Specifies the status of the listing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneListingsApi>))]
public sealed class StatusAmazonDataZoneListingsApi : OpenStringEnum<StatusAmazonDataZoneListingsApi>
{
    private StatusAmazonDataZoneListingsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneListingsApi Creating = new("CREATING");

    public static readonly StatusAmazonDataZoneListingsApi Active = new("ACTIVE");

    public static readonly StatusAmazonDataZoneListingsApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
