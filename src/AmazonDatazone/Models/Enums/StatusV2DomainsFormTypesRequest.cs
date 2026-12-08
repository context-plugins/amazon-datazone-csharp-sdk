using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of this Amazon DataZone metadata form type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusV2DomainsFormTypesRequest>))]
public sealed class StatusV2DomainsFormTypesRequest : OpenStringEnum<StatusV2DomainsFormTypesRequest>
{
    private StatusV2DomainsFormTypesRequest(string value) : base(value)
    {
    }

    public static readonly StatusV2DomainsFormTypesRequest Enabled = new("ENABLED");

    public static readonly StatusV2DomainsFormTypesRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
