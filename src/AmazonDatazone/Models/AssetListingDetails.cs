using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record AssetListingDetails
{
    /// <summary>
    /// The identifier of an asset published in an Amazon DataZone catalog.
    /// </summary>
    [JsonPropertyName("listingId")]
    public required string ListingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of an asset published in an Amazon DataZone catalog.
    /// </summary>
    [JsonPropertyName("listingStatus")]
    public required ListingStatus ListingStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
