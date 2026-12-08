using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The search filter explresison type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonDataZoneDataSourcesApi>))]
public sealed class TypeAmazonDataZoneDataSourcesApi : OpenStringEnum<TypeAmazonDataZoneDataSourcesApi>
{
    private TypeAmazonDataZoneDataSourcesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonDataZoneDataSourcesApi Include = new("INCLUDE");

    public static readonly TypeAmazonDataZoneDataSourcesApi Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
