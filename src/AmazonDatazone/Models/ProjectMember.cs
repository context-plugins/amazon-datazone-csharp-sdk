using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record ProjectMember
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("memberDetails")]
    public required MemberDetails MemberDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The designated role of a project member.
    /// </summary>
    [JsonPropertyName("designation")]
    public required Designation Designation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user-created designation held by the project member when designation is USER_CREATED_DESIGNATION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userCreatedDesignationId")]
    public string? UserCreatedDesignationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
