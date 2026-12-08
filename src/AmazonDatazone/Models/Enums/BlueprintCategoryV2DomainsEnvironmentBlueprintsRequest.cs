using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The category of the Amazon DataZone blueprint. The only valid value is TOOLING, which creates a blueprint that provisions the tooling resources of a project.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlueprintCategoryV2DomainsEnvironmentBlueprintsRequest>))]
public sealed class BlueprintCategoryV2DomainsEnvironmentBlueprintsRequest : OpenStringEnum<BlueprintCategoryV2DomainsEnvironmentBlueprintsRequest>
{
    private BlueprintCategoryV2DomainsEnvironmentBlueprintsRequest(string value) : base(value)
    {
    }

    public static readonly BlueprintCategoryV2DomainsEnvironmentBlueprintsRequest Tooling = new("TOOLING");

    public TResult Match<TResult>(Func<TResult> onTooling, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tooling => onTooling(),
            _ => otherwise(Value)
        };

    public void Match(Action onTooling, Action<string> otherwise)
    {
        if (this == Tooling) onTooling();
        else otherwise(Value);
    }
}
