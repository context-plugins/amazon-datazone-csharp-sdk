using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record GetEnvironmentProfileOutput
{
    /// <summary>
    /// The ID of the environment profile.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon DataZone domain in which this environment profile exists.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services account where this environment profile exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services region where this environment profile exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountRegion")]
    public string? AwsAccountRegion { get; init; }

    /// <summary>
    /// The Amazon DataZone user who created this environment profile.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when this environment profile was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when this environment profile was upated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The name of the environment profile.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the environment profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the blueprint with which this environment profile is created.
    /// </summary>
    [JsonPropertyName("environmentBlueprintId")]
    public required string EnvironmentBlueprintId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon DataZone project in which this environment profile is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectId")]
    public string? ProjectId { get; init; }

    /// <summary>
    /// The user parameters of the environment profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userParameters")]
    public IReadOnlyList<CustomParameter>? UserParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEnvironmentProfileOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && DomainId.ValueEquals(other.DomainId)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && AwsAccountRegion.ValueEquals(other.AwsAccountRegion)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EnvironmentBlueprintId.ValueEquals(other.EnvironmentBlueprintId)
            && ProjectId.ValueEquals(other.ProjectId)
            && UserParameters.ValueEquals(other.UserParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(DomainId);
        hash.AddValue(AwsAccountId);
        hash.AddValue(AwsAccountRegion);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EnvironmentBlueprintId);
        hash.AddValue(ProjectId);
        hash.AddValue(UserParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
