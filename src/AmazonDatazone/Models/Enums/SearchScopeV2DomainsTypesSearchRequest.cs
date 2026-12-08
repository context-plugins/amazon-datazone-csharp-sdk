using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Specifies the scope of the search for types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SearchScopeV2DomainsTypesSearchRequest>))]
public sealed class SearchScopeV2DomainsTypesSearchRequest : OpenStringEnum<SearchScopeV2DomainsTypesSearchRequest>
{
    private SearchScopeV2DomainsTypesSearchRequest(string value) : base(value)
    {
    }

    public static readonly SearchScopeV2DomainsTypesSearchRequest AssetType = new("ASSET_TYPE");

    public static readonly SearchScopeV2DomainsTypesSearchRequest FormType = new("FORM_TYPE");

    public static readonly SearchScopeV2DomainsTypesSearchRequest LineageNodeType = new("LINEAGE_NODE_TYPE");

    public TResult Match<TResult>(Func<TResult> onAssetType,
        Func<TResult> onFormType,
        Func<TResult> onLineageNodeType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AssetType => onAssetType(),
            _ when this == FormType => onFormType(),
            _ when this == LineageNodeType => onLineageNodeType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssetType, Action onFormType, Action onLineageNodeType, Action<string> otherwise)
    {
        if (this == AssetType) onAssetType();
        else if (this == FormType) onFormType();
        else if (this == LineageNodeType) onLineageNodeType();
        else otherwise(Value);
    }
}
