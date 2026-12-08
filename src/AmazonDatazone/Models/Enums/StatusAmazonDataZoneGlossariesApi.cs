using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of this business glossary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonDataZoneGlossariesApi>))]
public sealed class StatusAmazonDataZoneGlossariesApi : OpenStringEnum<StatusAmazonDataZoneGlossariesApi>
{
    private StatusAmazonDataZoneGlossariesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonDataZoneGlossariesApi Disabled = new("DISABLED");

    public static readonly StatusAmazonDataZoneGlossariesApi Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
