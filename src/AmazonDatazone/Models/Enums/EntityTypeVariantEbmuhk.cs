using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntityTypeVariantEbmuhk>))]
public sealed class EntityTypeVariantEbmuhk : OpenStringEnum<EntityTypeVariantEbmuhk>
{
    private EntityTypeVariantEbmuhk(string value) : base(value)
    {
    }

    public static readonly EntityTypeVariantEbmuhk Asset = new("ASSET");

    public static readonly EntityTypeVariantEbmuhk Listing = new("LISTING");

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
