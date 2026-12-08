using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Specifies the user type for the SearchUserProfiles action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserType>))]
public sealed class UserType : OpenStringEnum<UserType>
{
    private UserType(string value) : base(value)
    {
    }

    public static readonly UserType SsoUser = new("SSO_USER");

    public static readonly UserType DatazoneUser = new("DATAZONE_USER");

    public static readonly UserType DatazoneSsoUser = new("DATAZONE_SSO_USER");

    public static readonly UserType DatazoneIamUser = new("DATAZONE_IAM_USER");

    public TResult Match<TResult>(Func<TResult> onSsoUser,
        Func<TResult> onDatazoneUser,
        Func<TResult> onDatazoneSsoUser,
        Func<TResult> onDatazoneIamUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsoUser => onSsoUser(),
            _ when this == DatazoneUser => onDatazoneUser(),
            _ when this == DatazoneSsoUser => onDatazoneSsoUser(),
            _ when this == DatazoneIamUser => onDatazoneIamUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsoUser,
        Action onDatazoneUser,
        Action onDatazoneSsoUser,
        Action onDatazoneIamUser,
        Action<string> otherwise)
    {
        if (this == SsoUser) onSsoUser();
        else if (this == DatazoneUser) onDatazoneUser();
        else if (this == DatazoneSsoUser) onDatazoneSsoUser();
        else if (this == DatazoneIamUser) onDatazoneIamUser();
        else otherwise(Value);
    }
}
