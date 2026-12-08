using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record ProjectPolicyGrantPrincipal
{
    /// <summary>
    /// The project designation of the project policy grant principal.
    /// </summary>
    [JsonPropertyName("projectDesignation")]
    public required ProjectDesignation ProjectDesignation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user-created designation granted to the project principal. Required when projectDesignation is USER_CREATED_DESIGNATION; must not be provided otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userCreatedDesignationId")]
    public string? UserCreatedDesignationId { get; init; }

    /// <summary>
    /// The project ID of the project policy grant principal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectIdentifier")]
    public string? ProjectIdentifier { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectGrantFilter")]
    public ProjectGrantFilter? ProjectGrantFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
