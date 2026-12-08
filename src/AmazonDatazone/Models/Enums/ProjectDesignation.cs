using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The project designation of the project policy grant principal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProjectDesignation>))]
public sealed class ProjectDesignation : OpenStringEnum<ProjectDesignation>
{
    private ProjectDesignation(string value) : base(value)
    {
    }

    public static readonly ProjectDesignation Owner = new("OWNER");

    public static readonly ProjectDesignation Contributor = new("CONTRIBUTOR");

    public static readonly ProjectDesignation ProjectCatalogSteward = new("PROJECT_CATALOG_STEWARD");

    public static readonly ProjectDesignation UserCreatedDesignation = new("USER_CREATED_DESIGNATION");

    public TResult Match<TResult>(Func<TResult> onOwner,
        Func<TResult> onContributor,
        Func<TResult> onProjectCatalogSteward,
        Func<TResult> onUserCreatedDesignation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Owner => onOwner(),
            _ when this == Contributor => onContributor(),
            _ when this == ProjectCatalogSteward => onProjectCatalogSteward(),
            _ when this == UserCreatedDesignation => onUserCreatedDesignation(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwner,
        Action onContributor,
        Action onProjectCatalogSteward,
        Action onUserCreatedDesignation,
        Action<string> otherwise)
    {
        if (this == Owner) onOwner();
        else if (this == Contributor) onContributor();
        else if (this == ProjectCatalogSteward) onProjectCatalogSteward();
        else if (this == UserCreatedDesignation) onUserCreatedDesignation();
        else otherwise(Value);
    }
}
