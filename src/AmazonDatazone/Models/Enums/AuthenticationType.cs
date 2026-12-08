using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The authentication type of a connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationType>))]
public sealed class AuthenticationType : OpenStringEnum<AuthenticationType>
{
    private AuthenticationType(string value) : base(value)
    {
    }

    public static readonly AuthenticationType Basic = new("BASIC");

    public static readonly AuthenticationType Oauth2 = new("OAUTH2");

    public static readonly AuthenticationType Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onBasic,
        Func<TResult> onOauth2,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Oauth2 => onOauth2(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onOauth2, Action onCustom, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Oauth2) onOauth2();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
