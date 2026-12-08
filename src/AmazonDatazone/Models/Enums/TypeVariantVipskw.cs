using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeVariantVipskw>))]
public sealed class TypeVariantVipskw : OpenStringEnum<TypeVariantVipskw>
{
    private TypeVariantVipskw(string value) : base(value)
    {
    }

    public static readonly TypeVariantVipskw BusinessDescriptions = new("BUSINESS_DESCRIPTIONS");

    public static readonly TypeVariantVipskw BusinessNames = new("BUSINESS_NAMES");

    public static readonly TypeVariantVipskw BusinessGlossaryAssociations = new("BUSINESS_GLOSSARY_ASSOCIATIONS");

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
