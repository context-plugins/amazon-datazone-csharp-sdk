using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the policy that you want to remove.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest>))]
public sealed class PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest : OpenStringEnum<PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest>
{
    private PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest(string value) : base(value)
    {
    }

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateDomainUnit = new(
        "CREATE_DOMAIN_UNIT");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest OverrideDomainUnitOwners = new(
        "OVERRIDE_DOMAIN_UNIT_OWNERS");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest AddToProjectMemberPool = new(
        "ADD_TO_PROJECT_MEMBER_POOL");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest OverrideProjectOwners = new(
        "OVERRIDE_PROJECT_OWNERS");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateGlossary = new(
        "CREATE_GLOSSARY");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateFormType = new(
        "CREATE_FORM_TYPE");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateAssetType = new(
        "CREATE_ASSET_TYPE");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateProject = new(
        "CREATE_PROJECT");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateEnvironmentProfile = new(
        "CREATE_ENVIRONMENT_PROFILE");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest DelegateCreateEnvironmentProfile = new(
        "DELEGATE_CREATE_ENVIRONMENT_PROFILE");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateEnvironment = new(
        "CREATE_ENVIRONMENT");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateEnvironmentFromBlueprint = new(
        "CREATE_ENVIRONMENT_FROM_BLUEPRINT");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest CreateProjectFromProjectProfile = new(
        "CREATE_PROJECT_FROM_PROJECT_PROFILE");

    public static readonly PolicyTypeV2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest UseAssetType = new(
        "USE_ASSET_TYPE");

    public TResult Match<TResult>(Func<TResult> onCreateDomainUnit,
        Func<TResult> onOverrideDomainUnitOwners,
        Func<TResult> onAddToProjectMemberPool,
        Func<TResult> onOverrideProjectOwners,
        Func<TResult> onCreateGlossary,
        Func<TResult> onCreateFormType,
        Func<TResult> onCreateAssetType,
        Func<TResult> onCreateProject,
        Func<TResult> onCreateEnvironmentProfile,
        Func<TResult> onDelegateCreateEnvironmentProfile,
        Func<TResult> onCreateEnvironment,
        Func<TResult> onCreateEnvironmentFromBlueprint,
        Func<TResult> onCreateProjectFromProjectProfile,
        Func<TResult> onUseAssetType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateDomainUnit => onCreateDomainUnit(),
            _ when this == OverrideDomainUnitOwners => onOverrideDomainUnitOwners(),
            _ when this == AddToProjectMemberPool => onAddToProjectMemberPool(),
            _ when this == OverrideProjectOwners => onOverrideProjectOwners(),
            _ when this == CreateGlossary => onCreateGlossary(),
            _ when this == CreateFormType => onCreateFormType(),
            _ when this == CreateAssetType => onCreateAssetType(),
            _ when this == CreateProject => onCreateProject(),
            _ when this == CreateEnvironmentProfile => onCreateEnvironmentProfile(),
            _ when this == DelegateCreateEnvironmentProfile => onDelegateCreateEnvironmentProfile(),
            _ when this == CreateEnvironment => onCreateEnvironment(),
            _ when this == CreateEnvironmentFromBlueprint => onCreateEnvironmentFromBlueprint(),
            _ when this == CreateProjectFromProjectProfile => onCreateProjectFromProjectProfile(),
            _ when this == UseAssetType => onUseAssetType(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateDomainUnit,
        Action onOverrideDomainUnitOwners,
        Action onAddToProjectMemberPool,
        Action onOverrideProjectOwners,
        Action onCreateGlossary,
        Action onCreateFormType,
        Action onCreateAssetType,
        Action onCreateProject,
        Action onCreateEnvironmentProfile,
        Action onDelegateCreateEnvironmentProfile,
        Action onCreateEnvironment,
        Action onCreateEnvironmentFromBlueprint,
        Action onCreateProjectFromProjectProfile,
        Action onUseAssetType,
        Action<string> otherwise)
    {
        if (this == CreateDomainUnit) onCreateDomainUnit();
        else if (this == OverrideDomainUnitOwners) onOverrideDomainUnitOwners();
        else if (this == AddToProjectMemberPool) onAddToProjectMemberPool();
        else if (this == OverrideProjectOwners) onOverrideProjectOwners();
        else if (this == CreateGlossary) onCreateGlossary();
        else if (this == CreateFormType) onCreateFormType();
        else if (this == CreateAssetType) onCreateAssetType();
        else if (this == CreateProject) onCreateProject();
        else if (this == CreateEnvironmentProfile) onCreateEnvironmentProfile();
        else if (this == DelegateCreateEnvironmentProfile) onDelegateCreateEnvironmentProfile();
        else if (this == CreateEnvironment) onCreateEnvironment();
        else if (this == CreateEnvironmentFromBlueprint) onCreateEnvironmentFromBlueprint();
        else if (this == CreateProjectFromProjectProfile) onCreateProjectFromProjectProfile();
        else if (this == UseAssetType) onUseAssetType();
        else otherwise(Value);
    }
}
