using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateConnectionOutput
{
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
    /// The configurations of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// The connection description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the domain where the connection is created.
    /// </summary>
    [JsonPropertyName("domainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the domain unit where the connection is created.
    /// </summary>
    [JsonPropertyName("domainUnitId")]
    public required string DomainUnitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the environment where the connection is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentId")]
    public string? EnvironmentId { get; init; }

    /// <summary>
    /// The connection name.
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
    /// The ID of the project where the connection is created.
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
    /// The connection type.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeEnum Type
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

    public virtual bool Equals(CreateConnectionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionId.ValueEquals(other.ConnectionId)
            && Configurations.ValueEquals(other.Configurations)
            && Description.ValueEquals(other.Description)
            && DomainId.ValueEquals(other.DomainId)
            && DomainUnitId.ValueEquals(other.DomainUnitId)
            && EnvironmentId.ValueEquals(other.EnvironmentId)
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
        hash.AddValue(ConnectionId);
        hash.AddValue(Configurations);
        hash.AddValue(Description);
        hash.AddValue(DomainId);
        hash.AddValue(DomainUnitId);
        hash.AddValue(EnvironmentId);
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
