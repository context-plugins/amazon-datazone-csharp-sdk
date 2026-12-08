using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntityTypeAsset>))]
public sealed class EntityTypeAsset : OpenStringEnum<EntityTypeAsset>
{
    private EntityTypeAsset(string value) : base(value)
    {
    }

    public static readonly EntityTypeAsset Asset = new("ASSET");

    public TResult Match<TResult>(Func<TResult> onAsset, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asset => onAsset(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsset, Action<string> otherwise)
    {
        if (this == Asset) onAsset();
        else otherwise(Value);
    }
}
