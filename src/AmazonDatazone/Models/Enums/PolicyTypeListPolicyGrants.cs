using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PolicyTypeListPolicyGrants>))]
public sealed class PolicyTypeListPolicyGrants : OpenStringEnum<PolicyTypeListPolicyGrants>
{
    private PolicyTypeListPolicyGrants(string value) : base(value)
    {
    }

    public static readonly PolicyTypeListPolicyGrants CreateDomainUnit = new("CREATE_DOMAIN_UNIT");

    public static readonly PolicyTypeListPolicyGrants OverrideDomainUnitOwners = new("OVERRIDE_DOMAIN_UNIT_OWNERS");

    public static readonly PolicyTypeListPolicyGrants AddToProjectMemberPool = new("ADD_TO_PROJECT_MEMBER_POOL");

    public static readonly PolicyTypeListPolicyGrants OverrideProjectOwners = new("OVERRIDE_PROJECT_OWNERS");

    public static readonly PolicyTypeListPolicyGrants CreateGlossary = new("CREATE_GLOSSARY");

    public static readonly PolicyTypeListPolicyGrants CreateFormType = new("CREATE_FORM_TYPE");

    public static readonly PolicyTypeListPolicyGrants CreateAssetType = new("CREATE_ASSET_TYPE");

    public static readonly PolicyTypeListPolicyGrants CreateProject = new("CREATE_PROJECT");

    public static readonly PolicyTypeListPolicyGrants CreateEnvironmentProfile = new("CREATE_ENVIRONMENT_PROFILE");

    public static readonly PolicyTypeListPolicyGrants DelegateCreateEnvironmentProfile = new(
        "DELEGATE_CREATE_ENVIRONMENT_PROFILE");

    public static readonly PolicyTypeListPolicyGrants CreateEnvironment = new("CREATE_ENVIRONMENT");

    public static readonly PolicyTypeListPolicyGrants CreateEnvironmentFromBlueprint = new(
        "CREATE_ENVIRONMENT_FROM_BLUEPRINT");

    public static readonly PolicyTypeListPolicyGrants CreateProjectFromProjectProfile = new(
        "CREATE_PROJECT_FROM_PROJECT_PROFILE");

    public static readonly PolicyTypeListPolicyGrants UseAssetType = new("USE_ASSET_TYPE");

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
