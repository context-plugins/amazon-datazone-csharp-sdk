using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UsageRestriction>))]
public sealed class UsageRestriction : OpenStringEnum<UsageRestriction>
{
    private UsageRestriction(string value) : base(value)
    {
    }

    public static readonly UsageRestriction AssetGovernedTerms = new("ASSET_GOVERNED_TERMS");

    public TResult Match<TResult>(Func<TResult> onAssetGovernedTerms, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AssetGovernedTerms => onAssetGovernedTerms(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssetGovernedTerms, Action<string> otherwise)
    {
        if (this == AssetGovernedTerms) onAssetGovernedTerms();
        else otherwise(Value);
    }
}
