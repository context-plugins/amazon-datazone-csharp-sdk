using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeGetUserProfile>))]
public sealed class TypeGetUserProfile : OpenStringEnum<TypeGetUserProfile>
{
    private TypeGetUserProfile(string value) : base(value)
    {
    }

    public static readonly TypeGetUserProfile Iam = new("IAM");

    public static readonly TypeGetUserProfile Sso = new("SSO");

    public TResult Match<TResult>(Func<TResult> onIam, Func<TResult> onSso, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iam => onIam(),
            _ when this == Sso => onSso(),
            _ => otherwise(Value)
        };

    public void Match(Action onIam, Action onSso, Action<string> otherwise)
    {
        if (this == Iam) onIam();
        else if (this == Sso) onSso();
        else otherwise(Value);
    }
}
