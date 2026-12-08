using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record GetProjectProfileOutput
{
    /// <summary>
    /// The ID of the domain of the project profile.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the project profile.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the project profile.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The status of the project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusVariantIaslyb? Status { get; init; }

    /// <summary>
    /// The resource tags of the project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectResourceTags")]
    public IReadOnlyList<ResourceTagParameter>? ProjectResourceTags { get; init; }

    /// <summary>
    /// Specifies whether custom project resource tags are supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowCustomProjectResourceTags")]
    public bool? AllowCustomProjectResourceTags { get; init; }

    /// <summary>
    /// Field viewable through the UI that provides a project user with the allowed resource tag specifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectResourceTagsDescription")]
    public string? ProjectResourceTagsDescription { get; init; }

    /// <summary>
    /// The environment configurations of the project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentConfigurations")]
    public IReadOnlyList<EnvironmentConfiguration>? EnvironmentConfigurations { get; init; }

    /// <summary>
    /// The user who created the project profile.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the project profile was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when project profile was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public string? LastUpdatedAt { get; init; }

    /// <summary>
    /// The ID of the domain unit of the project profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainUnitId")]
    public string? DomainUnitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetProjectProfileOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && ProjectResourceTags.ValueEquals(other.ProjectResourceTags)
            && AllowCustomProjectResourceTags.ValueEquals(other.AllowCustomProjectResourceTags)
            && ProjectResourceTagsDescription.ValueEquals(other.ProjectResourceTagsDescription)
            && EnvironmentConfigurations.ValueEquals(other.EnvironmentConfigurations)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && DomainUnitId.ValueEquals(other.DomainUnitId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainId);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(ProjectResourceTags);
        hash.AddValue(AllowCustomProjectResourceTags);
        hash.AddValue(ProjectResourceTagsDescription);
        hash.AddValue(EnvironmentConfigurations);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(DomainUnitId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
