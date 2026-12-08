using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Specifies whether the data source is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnableSetting>))]
public sealed class EnableSetting : OpenStringEnum<EnableSetting>
{
    private EnableSetting(string value) : base(value)
    {
    }

    public static readonly EnableSetting Enabled = new("ENABLED");

    public static readonly EnableSetting Disabled = new("DISABLED");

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
