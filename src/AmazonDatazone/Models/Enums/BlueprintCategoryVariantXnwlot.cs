using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The category of the environment blueprint. The only valid value is TOOLING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlueprintCategoryVariantXnwlot>))]
public sealed class BlueprintCategoryVariantXnwlot : OpenStringEnum<BlueprintCategoryVariantXnwlot>
{
    private BlueprintCategoryVariantXnwlot(string value) : base(value)
    {
    }

    public static readonly BlueprintCategoryVariantXnwlot Tooling = new("TOOLING");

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
