using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The classification of this designation. Valid values: MANAGED — System-defined designations that cannot be modified or deleted. USER_CREATED — Designations created through CreateDesignation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesignationType>))]
public sealed class DesignationType : OpenStringEnum<DesignationType>
{
    private DesignationType(string value) : base(value)
    {
    }

    public static readonly DesignationType Managed = new("MANAGED");

    public static readonly DesignationType UserCreated = new("USER_CREATED");

    public TResult Match<TResult>(Func<TResult> onManaged,
        Func<TResult> onUserCreated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Managed => onManaged(),
            _ when this == UserCreated => onUserCreated(),
            _ => otherwise(Value)
        };

    public void Match(Action onManaged, Action onUserCreated, Action<string> otherwise)
    {
        if (this == Managed) onManaged();
        else if (this == UserCreated) onUserCreated();
        else otherwise(Value);
    }
}
