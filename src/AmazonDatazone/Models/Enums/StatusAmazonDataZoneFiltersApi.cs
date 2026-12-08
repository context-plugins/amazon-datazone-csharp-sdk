using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the asset filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneFiltersApi>))]
public sealed class StatusAmazonDataZoneFiltersApi : OpenStringEnum<StatusAmazonDataZoneFiltersApi>
{
    private StatusAmazonDataZoneFiltersApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneFiltersApi Valid = new("VALID");

    public static readonly StatusAmazonDataZoneFiltersApi Invalid = new("INVALID");

    public TResult Match<TResult>(Func<TResult> onValid, Func<TResult> onInvalid, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Valid => onValid(),
            _ when this == Invalid => onInvalid(),
            _ => otherwise(Value)
        };

    public void Match(Action onValid, Action onInvalid, Action<string> otherwise)
    {
        if (this == Valid) onValid();
        else if (this == Invalid) onInvalid();
        else otherwise(Value);
    }
}
