using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record OAuth2PropertiesPatch
{
    /// <summary>
    /// The OAuth2 grant type of the OAuth2 properties to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuth2GrantType")]
    public OAuth2GrantTypeOAuth2PropertiesPatch? OAuth2GrantType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuth2ClientApplication")]
    public OAuth2ClientApplication? OAuth2ClientApplication { get; init; }

    /// <summary>
    /// The OAuth2 token URL of the OAuth2 properties to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenUrl")]
    public string? TokenUrl { get; init; }

    /// <summary>
    /// The OAuth2 token URL parameter map of the OAuth2 properties to update, for example the scope. If you specify an empty map, the existing parameters are kept.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenUrlParametersMap")]
    public IReadOnlyDictionary<string, string>? TokenUrlParametersMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OAuth2PropertiesPatch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OAuth2GrantType.ValueEquals(other.OAuth2GrantType)
            && OAuth2ClientApplication.ValueEquals(other.OAuth2ClientApplication)
            && TokenUrl.ValueEquals(other.TokenUrl)
            && TokenUrlParametersMap.ValueEquals(other.TokenUrlParametersMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OAuth2GrantType);
        hash.AddValue(OAuth2ClientApplication);
        hash.AddValue(TokenUrl);
        hash.AddValue(TokenUrlParametersMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
