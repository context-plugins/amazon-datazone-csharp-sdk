using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the asset for which you want to get the data point.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityTypeAmazonDataZoneTimeSeriesDataPointsApi>))]
public sealed class EntityTypeAmazonDataZoneTimeSeriesDataPointsApi : OpenStringEnum<EntityTypeAmazonDataZoneTimeSeriesDataPointsApi>
{
    private EntityTypeAmazonDataZoneTimeSeriesDataPointsApi(string value) : base(value)
    {
    }

    public static readonly EntityTypeAmazonDataZoneTimeSeriesDataPointsApi Asset = new("ASSET");

    public static readonly EntityTypeAmazonDataZoneTimeSeriesDataPointsApi Listing = new("LISTING");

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
