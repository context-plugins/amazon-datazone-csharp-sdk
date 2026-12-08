using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The role of the resource mentioned in a notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Role>))]
public sealed class Role : OpenStringEnum<Role>
{
    private Role(string value) : base(value)
    {
    }

    public static readonly Role ProjectOwner = new("PROJECT_OWNER");

    public static readonly Role ProjectContributor = new("PROJECT_CONTRIBUTOR");

    public static readonly Role ProjectViewer = new("PROJECT_VIEWER");

    public static readonly Role DomainOwner = new("DOMAIN_OWNER");

    public static readonly Role ProjectSubscriber = new("PROJECT_SUBSCRIBER");

    public TResult Match<TResult>(Func<TResult> onProjectOwner,
        Func<TResult> onProjectContributor,
        Func<TResult> onProjectViewer,
        Func<TResult> onDomainOwner,
        Func<TResult> onProjectSubscriber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProjectOwner => onProjectOwner(),
            _ when this == ProjectContributor => onProjectContributor(),
            _ when this == ProjectViewer => onProjectViewer(),
            _ when this == DomainOwner => onDomainOwner(),
            _ when this == ProjectSubscriber => onProjectSubscriber(),
            _ => otherwise(Value)
        };

    public void Match(Action onProjectOwner,
        Action onProjectContributor,
        Action onProjectViewer,
        Action onDomainOwner,
        Action onProjectSubscriber,
        Action<string> otherwise)
    {
        if (this == ProjectOwner) onProjectOwner();
        else if (this == ProjectContributor) onProjectContributor();
        else if (this == ProjectViewer) onProjectViewer();
        else if (this == DomainOwner) onDomainOwner();
        else if (this == ProjectSubscriber) onProjectSubscriber();
        else otherwise(Value);
    }
}
