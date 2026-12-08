using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListAssetFilters>))]
public sealed class StatusListAssetFilters : OpenStringEnum<StatusListAssetFilters>
{
    private StatusListAssetFilters(string value) : base(value)
    {
    }

    public static readonly StatusListAssetFilters Valid = new("VALID");

    public static readonly StatusListAssetFilters Invalid = new("INVALID");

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
