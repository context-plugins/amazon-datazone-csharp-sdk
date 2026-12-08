using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The authentication type of a configurable action of a Amazon DataZone environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Auth>))]
public sealed class Auth : OpenStringEnum<Auth>
{
    private Auth(string value) : base(value)
    {
    }

    public static readonly Auth Iam = new("IAM");

    public static readonly Auth Https = new("HTTPS");

    public TResult Match<TResult>(Func<TResult> onIam, Func<TResult> onHttps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iam => onIam(),
            _ when this == Https => onHttps(),
            _ => otherwise(Value)
        };

    public void Match(Action onIam, Action onHttps, Action<string> otherwise)
    {
        if (this == Iam) onIam();
        else if (this == Https) onHttps();
        else otherwise(Value);
    }
}
