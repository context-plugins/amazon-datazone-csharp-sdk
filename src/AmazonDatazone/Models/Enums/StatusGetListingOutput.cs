using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the listing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetListingOutput>))]
public sealed class StatusGetListingOutput : OpenStringEnum<StatusGetListingOutput>
{
    private StatusGetListingOutput(string value) : base(value)
    {
    }

    public static readonly StatusGetListingOutput Creating = new("CREATING");

    public static readonly StatusGetListingOutput Active = new("ACTIVE");

    public static readonly StatusGetListingOutput Inactive = new("INACTIVE");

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
