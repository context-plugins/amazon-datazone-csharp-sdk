using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of an entity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityType>))]
public sealed class EntityType : OpenStringEnum<EntityType>
{
    private EntityType(string value) : base(value)
    {
    }

    public static readonly EntityType Asset = new("ASSET");

    public static readonly EntityType DataProduct = new("DATA_PRODUCT");

    public TResult Match<TResult>(Func<TResult> onAsset,
        Func<TResult> onDataProduct,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asset => onAsset(),
            _ when this == DataProduct => onDataProduct(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsset, Action onDataProduct, Action<string> otherwise)
    {
        if (this == Asset) onAsset();
        else if (this == DataProduct) onDataProduct();
        else otherwise(Value);
    }
}
