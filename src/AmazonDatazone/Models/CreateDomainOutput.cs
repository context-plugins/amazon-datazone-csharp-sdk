using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record CreateDomainOutput
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the root domain unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootDomainUnitId")]
    public string? RootDomainUnitId { get; init; }

    /// <summary>
    /// The name of the Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("singleSignOn")]
    public SingleSignOn? SingleSignOn { get; init; }

    /// <summary>
    /// The domain execution role that is created when an Amazon DataZone domain is created. The domain execution role is created in the Amazon Web Services account that houses the Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainExecutionRole")]
    public string? DomainExecutionRole { get; init; }

    /// <summary>
    /// The ARN of the Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The identifier of the Amazon Web Services Key Management Service (KMS) key that is used to encrypt the Amazon DataZone domain, metadata, and reporting data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyIdentifier")]
    public string? KmsKeyIdentifier { get; init; }

    /// <summary>
    /// The status of the Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonDataZoneDomainsApi? Status { get; init; }

    /// <summary>
    /// The URL of the data portal for this Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalUrl")]
    public string? PortalUrl { get; init; }

    /// <summary>
    /// The tags specified for the Amazon DataZone domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The version of the domain that is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainVersion")]
    public DomainVersion? DomainVersion { get; init; }

    /// <summary>
    /// Te service role of the domain that is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRole")]
    public string? ServiceRole { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDomainOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && RootDomainUnitId.ValueEquals(other.RootDomainUnitId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SingleSignOn.ValueEquals(other.SingleSignOn)
            && DomainExecutionRole.ValueEquals(other.DomainExecutionRole)
            && Arn.ValueEquals(other.Arn)
            && KmsKeyIdentifier.ValueEquals(other.KmsKeyIdentifier)
            && Status.ValueEquals(other.Status)
            && PortalUrl.ValueEquals(other.PortalUrl)
            && Tags.ValueEquals(other.Tags)
            && DomainVersion.ValueEquals(other.DomainVersion)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(RootDomainUnitId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SingleSignOn);
        hash.AddValue(DomainExecutionRole);
        hash.AddValue(Arn);
        hash.AddValue(KmsKeyIdentifier);
        hash.AddValue(Status);
        hash.AddValue(PortalUrl);
        hash.AddValue(Tags);
        hash.AddValue(DomainVersion);
        hash.AddValue(ServiceRole);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
