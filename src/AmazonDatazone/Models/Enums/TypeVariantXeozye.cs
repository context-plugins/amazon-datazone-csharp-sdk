using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the metadata generation run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantXeozye>))]
public sealed class TypeVariantXeozye : OpenStringEnum<TypeVariantXeozye>
{
    private TypeVariantXeozye(string value) : base(value)
    {
    }

    public static readonly TypeVariantXeozye BusinessDescriptions = new("BUSINESS_DESCRIPTIONS");

    public static readonly TypeVariantXeozye BusinessNames = new("BUSINESS_NAMES");

    public static readonly TypeVariantXeozye BusinessGlossaryAssociations = new("BUSINESS_GLOSSARY_ASSOCIATIONS");

    public TResult Match<TResult>(Func<TResult> onBusinessDescriptions,
        Func<TResult> onBusinessNames,
        Func<TResult> onBusinessGlossaryAssociations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BusinessDescriptions => onBusinessDescriptions(),
            _ when this == BusinessNames => onBusinessNames(),
            _ when this == BusinessGlossaryAssociations => onBusinessGlossaryAssociations(),
            _ => otherwise(Value)
        };

    public void Match(Action onBusinessDescriptions,
        Action onBusinessNames,
        Action onBusinessGlossaryAssociations,
        Action<string> otherwise)
    {
        if (this == BusinessDescriptions) onBusinessDescriptions();
        else if (this == BusinessNames) onBusinessNames();
        else if (this == BusinessGlossaryAssociations) onBusinessGlossaryAssociations();
        else otherwise(Value);
    }
}
