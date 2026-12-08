using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record GetConnectionOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionCredentials")]
    public ConnectionCredentials? ConnectionCredentials { get; init; }

    /// <summary>
    /// The configurations of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// The ID of the connection.
    /// </summary>
    [JsonPropertyName("connectionId")]
    public required string ConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Connection description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The domain ID of the connection.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The domain unit ID of the connection.
    /// </summary>
    [JsonPropertyName("domainUnitId")]
    public required string DomainUnitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentId")]
    public string? EnvironmentId { get; init; }

    /// <summary>
    /// The environment user role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentUserRole")]
    public string? EnvironmentUserRole { get; init; }

    /// <summary>
    /// The name of the connection.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The physical endpoints of the connection.
    /// </summary>
    [JsonPropertyName("physicalEndpoints")]
    public required IReadOnlyList<PhysicalEndpoint> PhysicalEndpoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectId")]
    public string? ProjectId { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("props")]
    public ConnectionPropertiesOutput? Props { get; init; }

    /// <summary>
    /// The type of the connection.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeGetConnectionOutput Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scope of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public Scope? Scope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetConnectionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionCredentials.ValueEquals(other.ConnectionCredentials)
            && Configurations.ValueEquals(other.Configurations)
            && ConnectionId.ValueEquals(other.ConnectionId)
            && Description.ValueEquals(other.Description)
            && DomainId.ValueEquals(other.DomainId)
            && DomainUnitId.ValueEquals(other.DomainUnitId)
            && EnvironmentId.ValueEquals(other.EnvironmentId)
            && EnvironmentUserRole.ValueEquals(other.EnvironmentUserRole)
            && Name.ValueEquals(other.Name)
            && PhysicalEndpoints.ValueEquals(other.PhysicalEndpoints)
            && ProjectId.ValueEquals(other.ProjectId)
            && Props.ValueEquals(other.Props)
            && Type.ValueEquals(other.Type)
            && Scope.ValueEquals(other.Scope)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionCredentials);
        hash.AddValue(Configurations);
        hash.AddValue(ConnectionId);
        hash.AddValue(Description);
        hash.AddValue(DomainId);
        hash.AddValue(DomainUnitId);
        hash.AddValue(EnvironmentId);
        hash.AddValue(EnvironmentUserRole);
        hash.AddValue(Name);
        hash.AddValue(PhysicalEndpoints);
        hash.AddValue(ProjectId);
        hash.AddValue(Props);
        hash.AddValue(Type);
        hash.AddValue(Scope);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
