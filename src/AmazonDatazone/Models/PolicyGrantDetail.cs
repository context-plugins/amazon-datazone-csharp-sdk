using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record PolicyGrantDetail
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createDomainUnit")]
    public CreateDomainUnitPolicyGrantDetail? CreateDomainUnit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideDomainUnitOwners")]
    public OverrideDomainUnitOwnersPolicyGrantDetail? OverrideDomainUnitOwners { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addToProjectMemberPool")]
    public AddToProjectMemberPoolPolicyGrantDetail? AddToProjectMemberPool { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideProjectOwners")]
    public OverrideProjectOwnersPolicyGrantDetail? OverrideProjectOwners { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createGlossary")]
    public CreateGlossaryPolicyGrantDetail? CreateGlossary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createFormType")]
    public CreateFormTypePolicyGrantDetail? CreateFormType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createAssetType")]
    public CreateAssetTypePolicyGrantDetail? CreateAssetType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createProject")]
    public CreateProjectPolicyGrantDetail? CreateProject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createEnvironmentProfile")]
    public CreateEnvironmentProfilePolicyGrantDetail? CreateEnvironmentProfile { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delegateCreateEnvironmentProfile")]
    public IReadOnlyDictionary<string, JsonElement>? DelegateCreateEnvironmentProfile
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createEnvironment")]
    public IReadOnlyDictionary<string, JsonElement>? CreateEnvironment
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createEnvironmentFromBlueprint")]
    public IReadOnlyDictionary<string, JsonElement>? CreateEnvironmentFromBlueprint
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createProjectFromProjectProfile")]
    public CreateProjectFromProjectProfilePolicyGrantDetail? CreateProjectFromProjectProfile { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useAssetType")]
    public UseAssetTypePolicyGrantDetail? UseAssetType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PolicyGrantDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreateDomainUnit.ValueEquals(other.CreateDomainUnit)
            && OverrideDomainUnitOwners.ValueEquals(other.OverrideDomainUnitOwners)
            && AddToProjectMemberPool.ValueEquals(other.AddToProjectMemberPool)
            && OverrideProjectOwners.ValueEquals(other.OverrideProjectOwners)
            && CreateGlossary.ValueEquals(other.CreateGlossary)
            && CreateFormType.ValueEquals(other.CreateFormType)
            && CreateAssetType.ValueEquals(other.CreateAssetType)
            && CreateProject.ValueEquals(other.CreateProject)
            && CreateEnvironmentProfile.ValueEquals(other.CreateEnvironmentProfile)
            && DelegateCreateEnvironmentProfile.ValueEquals(other.DelegateCreateEnvironmentProfile)
            && CreateEnvironment.ValueEquals(other.CreateEnvironment)
            && CreateEnvironmentFromBlueprint.ValueEquals(other.CreateEnvironmentFromBlueprint)
            && CreateProjectFromProjectProfile.ValueEquals(other.CreateProjectFromProjectProfile)
            && UseAssetType.ValueEquals(other.UseAssetType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreateDomainUnit);
        hash.AddValue(OverrideDomainUnitOwners);
        hash.AddValue(AddToProjectMemberPool);
        hash.AddValue(OverrideProjectOwners);
        hash.AddValue(CreateGlossary);
        hash.AddValue(CreateFormType);
        hash.AddValue(CreateAssetType);
        hash.AddValue(CreateProject);
        hash.AddValue(CreateEnvironmentProfile);
        hash.AddValue(DelegateCreateEnvironmentProfile);
        hash.AddValue(CreateEnvironment);
        hash.AddValue(CreateEnvironmentFromBlueprint);
        hash.AddValue(CreateProjectFromProjectProfile);
        hash.AddValue(UseAssetType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
