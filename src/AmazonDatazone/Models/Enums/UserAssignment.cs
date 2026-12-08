using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The single sign-on user assignment in Amazon DataZone.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserAssignment>))]
public sealed class UserAssignment : OpenStringEnum<UserAssignment>
{
    private UserAssignment(string value) : base(value)
    {
    }

    public static readonly UserAssignment Automatic = new("AUTOMATIC");

    public static readonly UserAssignment Manual = new("MANUAL");

    public TResult Match<TResult>(Func<TResult> onAutomatic, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onManual, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
