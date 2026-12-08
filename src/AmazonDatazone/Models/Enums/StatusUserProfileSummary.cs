using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the user profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUserProfileSummary>))]
public sealed class StatusUserProfileSummary : OpenStringEnum<StatusUserProfileSummary>
{
    private StatusUserProfileSummary(string value) : base(value)
    {
    }

    public static readonly StatusUserProfileSummary Assigned = new("ASSIGNED");

    public static readonly StatusUserProfileSummary NotAssigned = new("NOT_ASSIGNED");

    public static readonly StatusUserProfileSummary Activated = new("ACTIVATED");

    public static readonly StatusUserProfileSummary Deactivated = new("DEACTIVATED");

    public TResult Match<TResult>(Func<TResult> onAssigned,
        Func<TResult> onNotAssigned,
        Func<TResult> onActivated,
        Func<TResult> onDeactivated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assigned => onAssigned(),
            _ when this == NotAssigned => onNotAssigned(),
            _ when this == Activated => onActivated(),
            _ when this == Deactivated => onDeactivated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssigned,
        Action onNotAssigned,
        Action onActivated,
        Action onDeactivated,
        Action<string> otherwise)
    {
        if (this == Assigned) onAssigned();
        else if (this == NotAssigned) onNotAssigned();
        else if (this == Activated) onActivated();
        else if (this == Deactivated) onDeactivated();
        else otherwise(Value);
    }
}
