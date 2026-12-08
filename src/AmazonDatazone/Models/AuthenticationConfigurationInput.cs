using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record AuthenticationConfigurationInput
{
    /// <summary>
    /// The authentication type of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authenticationType")]
    public AuthenticationType? AuthenticationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuth2Properties")]
    public OAuth2Properties? OAuth2Properties { get; init; }

    /// <summary>
    /// The secret ARN of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretArn")]
    public string? SecretArn { get; init; }

    /// <summary>
    /// The KMS key ARN of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basicAuthenticationCredentials")]
    public BasicAuthenticationCredentials? BasicAuthenticationCredentials { get; init; }

    /// <summary>
    /// The custom authentication credentials of a connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAuthenticationCredentials")]
    public IReadOnlyDictionary<string, string>? CustomAuthenticationCredentials
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthenticationConfigurationInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthenticationType.ValueEquals(other.AuthenticationType)
            && OAuth2Properties.ValueEquals(other.OAuth2Properties)
            && SecretArn.ValueEquals(other.SecretArn)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && BasicAuthenticationCredentials.ValueEquals(other.BasicAuthenticationCredentials)
            && CustomAuthenticationCredentials.ValueEquals(other.CustomAuthenticationCredentials)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthenticationType);
        hash.AddValue(OAuth2Properties);
        hash.AddValue(SecretArn);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(BasicAuthenticationCredentials);
        hash.AddValue(CustomAuthenticationCredentials);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
