using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateListingChangeSetOutput
{
    /// <summary>
    /// The ID of the listing (a record of an asset at a given time).
    /// </summary>
    [JsonPropertyName("listingId")]
    public required string ListingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of a listing.
    /// </summary>
    [JsonPropertyName("listingRevision")]
    public required string ListingRevision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the status of the listing.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonDataZoneListingsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
