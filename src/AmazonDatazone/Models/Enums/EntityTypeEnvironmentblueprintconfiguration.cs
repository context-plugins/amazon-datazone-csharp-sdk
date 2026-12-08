using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntityTypeEnvironmentblueprintconfiguration>))]
public sealed class EntityTypeEnvironmentblueprintconfiguration : OpenStringEnum<EntityTypeEnvironmentblueprintconfiguration>
{
    private EntityTypeEnvironmentblueprintconfiguration(string value) : base(value)
    {
    }

    public static readonly EntityTypeEnvironmentblueprintconfiguration DomainUnit = new("DOMAIN_UNIT");

    public static readonly EntityTypeEnvironmentblueprintconfiguration EnvironmentBlueprintConfiguration = new(
        "ENVIRONMENT_BLUEPRINT_CONFIGURATION");

    public static readonly EntityTypeEnvironmentblueprintconfiguration EnvironmentProfile = new("ENVIRONMENT_PROFILE");

    public static readonly EntityTypeEnvironmentblueprintconfiguration AssetType = new("ASSET_TYPE");

    public TResult Match<TResult>(Func<TResult> onDomainUnit,
        Func<TResult> onEnvironmentBlueprintConfiguration,
        Func<TResult> onEnvironmentProfile,
        Func<TResult> onAssetType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DomainUnit => onDomainUnit(),
            _ when this == EnvironmentBlueprintConfiguration => onEnvironmentBlueprintConfiguration(),
            _ when this == EnvironmentProfile => onEnvironmentProfile(),
            _ when this == AssetType => onAssetType(),
            _ => otherwise(Value)
        };

    public void Match(Action onDomainUnit,
        Action onEnvironmentBlueprintConfiguration,
        Action onEnvironmentProfile,
        Action onAssetType,
        Action<string> otherwise)
    {
        if (this == DomainUnit) onDomainUnit();
        else if (this == EnvironmentBlueprintConfiguration) onEnvironmentBlueprintConfiguration();
        else if (this == EnvironmentProfile) onEnvironmentProfile();
        else if (this == AssetType) onAssetType();
        else otherwise(Value);
    }
}
