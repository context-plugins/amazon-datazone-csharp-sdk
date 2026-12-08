using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The mechanism used to resolve the account selection from the account pool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolutionStrategy>))]
public sealed class ResolutionStrategy : OpenStringEnum<ResolutionStrategy>
{
    private ResolutionStrategy(string value) : base(value)
    {
    }

    public static readonly ResolutionStrategy Manual = new("MANUAL");

    public TResult Match<TResult>(Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onManual, Action<string> otherwise)
    {
        if (this == Manual) onManual();
        else otherwise(Value);
    }
}
