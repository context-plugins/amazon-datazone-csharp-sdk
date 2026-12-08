using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntityTypeAssetListing>))]
public sealed class EntityTypeAssetListing : OpenStringEnum<EntityTypeAssetListing>
{
    private EntityTypeAssetListing(string value) : base(value)
    {
    }

    public static readonly EntityTypeAssetListing Asset = new("ASSET");

    public static readonly EntityTypeAssetListing Listing = new("LISTING");

    public TResult Match<TResult>(Func<TResult> onAsset, Func<TResult> onListing, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asset => onAsset(),
            _ when this == Listing => onListing(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsset, Action onListing, Action<string> otherwise)
    {
        if (this == Asset) onAsset();
        else if (this == Listing) onListing();
        else otherwise(Value);
    }
}
