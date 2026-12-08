using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The category to update. The only valid value is TOOLING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlueprintCategoryV2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint>))]
public sealed class BlueprintCategoryV2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint : OpenStringEnum<BlueprintCategoryV2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint>
{
    private BlueprintCategoryV2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint(string value) : base(value)
    {
    }

    public static readonly BlueprintCategoryV2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint Tooling = new(
        "TOOLING");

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
