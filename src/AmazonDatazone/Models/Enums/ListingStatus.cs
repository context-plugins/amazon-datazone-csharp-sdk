using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of an asset published in an Amazon DataZone catalog.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ListingStatus>))]
public sealed class ListingStatus : OpenStringEnum<ListingStatus>
{
    private ListingStatus(string value) : base(value)
    {
    }

    public static readonly ListingStatus Creating = new("CREATING");

    public static readonly ListingStatus Active = new("ACTIVE");

    public static readonly ListingStatus Inactive = new("INACTIVE");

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
