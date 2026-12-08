using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the user profile that are to be updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeV2DomainsUserProfilesRequest>))]
public sealed class TypeV2DomainsUserProfilesRequest : OpenStringEnum<TypeV2DomainsUserProfilesRequest>
{
    private TypeV2DomainsUserProfilesRequest(string value) : base(value)
    {
    }

    public static readonly TypeV2DomainsUserProfilesRequest Iam = new("IAM");

    public static readonly TypeV2DomainsUserProfilesRequest Sso = new("SSO");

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
