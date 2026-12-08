using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The classification of this designation. Valid values: MANAGED — System-defined designation. USER_CREATED — User-created designation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesignationTypeDesignationSummary>))]
public sealed class DesignationTypeDesignationSummary : OpenStringEnum<DesignationTypeDesignationSummary>
{
    private DesignationTypeDesignationSummary(string value) : base(value)
    {
    }

    public static readonly DesignationTypeDesignationSummary Managed = new("MANAGED");

    public static readonly DesignationTypeDesignationSummary UserCreated = new("USER_CREATED");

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
