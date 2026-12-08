using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the user profile that are to be updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusV2DomainsUserProfilesRequest>))]
public sealed class StatusV2DomainsUserProfilesRequest : OpenStringEnum<StatusV2DomainsUserProfilesRequest>
{
    private StatusV2DomainsUserProfilesRequest(string value) : base(value)
    {
    }

    public static readonly StatusV2DomainsUserProfilesRequest Assigned = new("ASSIGNED");

    public static readonly StatusV2DomainsUserProfilesRequest NotAssigned = new("NOT_ASSIGNED");

    public static readonly StatusV2DomainsUserProfilesRequest Activated = new("ACTIVATED");

    public static readonly StatusV2DomainsUserProfilesRequest Deactivated = new("DEACTIVATED");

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
