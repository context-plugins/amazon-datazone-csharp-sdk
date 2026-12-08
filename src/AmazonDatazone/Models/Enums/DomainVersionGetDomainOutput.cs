using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The version of the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainVersionGetDomainOutput>))]
public sealed class DomainVersionGetDomainOutput : OpenStringEnum<DomainVersionGetDomainOutput>
{
    private DomainVersionGetDomainOutput(string value) : base(value)
    {
    }

    public static readonly DomainVersionGetDomainOutput V1 = new("V1");

    public static readonly DomainVersionGetDomainOutput V2 = new("V2");

    public TResult Match<TResult>(Func<TResult> onV1, Func<TResult> onV2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V1 => onV1(),
            _ when this == V2 => onV2(),
            _ => otherwise(Value)
        };

    public void Match(Action onV1, Action onV2, Action<string> otherwise)
    {
        if (this == V1) onV1();
        else if (this == V2) onV2();
        else otherwise(Value);
    }
}
