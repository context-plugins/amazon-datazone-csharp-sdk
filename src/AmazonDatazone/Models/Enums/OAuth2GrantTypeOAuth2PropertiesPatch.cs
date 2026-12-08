using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The OAuth2 grant type of the OAuth2 properties to update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OAuth2GrantTypeOAuth2PropertiesPatch>))]
public sealed class OAuth2GrantTypeOAuth2PropertiesPatch : OpenStringEnum<OAuth2GrantTypeOAuth2PropertiesPatch>
{
    private OAuth2GrantTypeOAuth2PropertiesPatch(string value) : base(value)
    {
    }

    public static readonly OAuth2GrantTypeOAuth2PropertiesPatch AuthorizationCode = new("AUTHORIZATION_CODE");

    public static readonly OAuth2GrantTypeOAuth2PropertiesPatch ClientCredentials = new("CLIENT_CREDENTIALS");

    public static readonly OAuth2GrantTypeOAuth2PropertiesPatch JwtBearer = new("JWT_BEARER");

    public TResult Match<TResult>(Func<TResult> onAuthorizationCode,
        Func<TResult> onClientCredentials,
        Func<TResult> onJwtBearer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AuthorizationCode => onAuthorizationCode(),
            _ when this == ClientCredentials => onClientCredentials(),
            _ when this == JwtBearer => onJwtBearer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthorizationCode,
        Action onClientCredentials,
        Action onJwtBearer,
        Action<string> otherwise)
    {
        if (this == AuthorizationCode) onAuthorizationCode();
        else if (this == ClientCredentials) onClientCredentials();
        else if (this == JwtBearer) onJwtBearer();
        else otherwise(Value);
    }
}
