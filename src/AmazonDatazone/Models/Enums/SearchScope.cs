using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The scope of the search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SearchScope>))]
public sealed class SearchScope : OpenStringEnum<SearchScope>
{
    private SearchScope(string value) : base(value)
    {
    }

    public static readonly SearchScope Asset = new("ASSET");

    public static readonly SearchScope Glossary = new("GLOSSARY");

    public static readonly SearchScope GlossaryTerm = new("GLOSSARY_TERM");

    public static readonly SearchScope DataProduct = new("DATA_PRODUCT");

    public TResult Match<TResult>(Func<TResult> onAsset,
        Func<TResult> onGlossary,
        Func<TResult> onGlossaryTerm,
        Func<TResult> onDataProduct,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asset => onAsset(),
            _ when this == Glossary => onGlossary(),
            _ when this == GlossaryTerm => onGlossaryTerm(),
            _ when this == DataProduct => onDataProduct(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsset,
        Action onGlossary,
        Action onGlossaryTerm,
        Action onDataProduct,
        Action<string> otherwise)
    {
        if (this == Asset) onAsset();
        else if (this == Glossary) onGlossary();
        else if (this == GlossaryTerm) onGlossaryTerm();
        else if (this == DataProduct) onDataProduct();
        else otherwise(Value);
    }
}
