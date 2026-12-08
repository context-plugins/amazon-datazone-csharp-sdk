using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The designation of the project membership.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesignationV2DomainsProjectsCreateMembershipRequest>))]
public sealed class DesignationV2DomainsProjectsCreateMembershipRequest : OpenStringEnum<DesignationV2DomainsProjectsCreateMembershipRequest>
{
    private DesignationV2DomainsProjectsCreateMembershipRequest(string value) : base(value)
    {
    }

    public static readonly DesignationV2DomainsProjectsCreateMembershipRequest ProjectOwner = new("PROJECT_OWNER");

    public static readonly DesignationV2DomainsProjectsCreateMembershipRequest ProjectContributor = new(
        "PROJECT_CONTRIBUTOR");

    public static readonly DesignationV2DomainsProjectsCreateMembershipRequest ProjectCatalogViewer = new(
        "PROJECT_CATALOG_VIEWER");

    public static readonly DesignationV2DomainsProjectsCreateMembershipRequest ProjectCatalogConsumer = new(
        "PROJECT_CATALOG_CONSUMER");

    public static readonly DesignationV2DomainsProjectsCreateMembershipRequest ProjectCatalogSteward = new(
        "PROJECT_CATALOG_STEWARD");

    public static readonly DesignationV2DomainsProjectsCreateMembershipRequest UserCreatedDesignation = new(
        "USER_CREATED_DESIGNATION");

    public TResult Match<TResult>(Func<TResult> onProjectOwner,
        Func<TResult> onProjectContributor,
        Func<TResult> onProjectCatalogViewer,
        Func<TResult> onProjectCatalogConsumer,
        Func<TResult> onProjectCatalogSteward,
        Func<TResult> onUserCreatedDesignation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProjectOwner => onProjectOwner(),
            _ when this == ProjectContributor => onProjectContributor(),
            _ when this == ProjectCatalogViewer => onProjectCatalogViewer(),
            _ when this == ProjectCatalogConsumer => onProjectCatalogConsumer(),
            _ when this == ProjectCatalogSteward => onProjectCatalogSteward(),
            _ when this == UserCreatedDesignation => onUserCreatedDesignation(),
            _ => otherwise(Value)
        };

    public void Match(Action onProjectOwner,
        Action onProjectContributor,
        Action onProjectCatalogViewer,
        Action onProjectCatalogConsumer,
        Action onProjectCatalogSteward,
        Action onUserCreatedDesignation,
        Action<string> otherwise)
    {
        if (this == ProjectOwner) onProjectOwner();
        else if (this == ProjectContributor) onProjectContributor();
        else if (this == ProjectCatalogViewer) onProjectCatalogViewer();
        else if (this == ProjectCatalogConsumer) onProjectCatalogConsumer();
        else if (this == ProjectCatalogSteward) onProjectCatalogSteward();
        else if (this == UserCreatedDesignation) onUserCreatedDesignation();
        else otherwise(Value);
    }
}
