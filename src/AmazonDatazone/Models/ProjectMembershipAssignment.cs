using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record ProjectMembershipAssignment
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("member")]
    public required Member Member
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The designation of the project membership.
    /// </summary>
    [JsonPropertyName("designation")]
    public required DesignationV2DomainsProjectsCreateMembershipRequest Designation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user-created designation to assign to this member when creating the project. Required when designation is USER_CREATED_DESIGNATION; must not be provided otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userCreatedDesignationId")]
    public string? UserCreatedDesignationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
