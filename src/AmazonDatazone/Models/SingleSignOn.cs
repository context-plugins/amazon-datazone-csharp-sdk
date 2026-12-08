using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record SingleSignOn
{
    /// <summary>
    /// The type of single sign-on in Amazon DataZone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAmazonDataZoneDomainsApi? Type { get; init; }

    /// <summary>
    /// The single sign-on user assignment in Amazon DataZone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAssignment")]
    public UserAssignment? UserAssignment { get; init; }

    /// <summary>
    /// The ARN of the IDC instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idcInstanceArn")]
    public string? IdcInstanceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
