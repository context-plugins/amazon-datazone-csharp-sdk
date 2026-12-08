using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The enable setting of the data source that specifies whether the data source is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnableSettingDeleteDataSourceOutput>))]
public sealed class EnableSettingDeleteDataSourceOutput : OpenStringEnum<EnableSettingDeleteDataSourceOutput>
{
    private EnableSettingDeleteDataSourceOutput(string value) : base(value)
    {
    }

    public static readonly EnableSettingDeleteDataSourceOutput Enabled = new("ENABLED");

    public static readonly EnableSettingDeleteDataSourceOutput Disabled = new("DISABLED");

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
