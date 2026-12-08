using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The user type of the user for which the user profile is created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserTypeAmazonDataZoneUserProfilesApi>))]
public sealed class UserTypeAmazonDataZoneUserProfilesApi : OpenStringEnum<UserTypeAmazonDataZoneUserProfilesApi>
{
    private UserTypeAmazonDataZoneUserProfilesApi(string value) : base(value)
    {
    }

    public static readonly UserTypeAmazonDataZoneUserProfilesApi IamUser = new("IAM_USER");

    public static readonly UserTypeAmazonDataZoneUserProfilesApi IamRole = new("IAM_ROLE");

    public static readonly UserTypeAmazonDataZoneUserProfilesApi SsoUser = new("SSO_USER");

    public static readonly UserTypeAmazonDataZoneUserProfilesApi IamRoleSession = new("IAM_ROLE_SESSION");

    public TResult Match<TResult>(Func<TResult> onIamUser,
        Func<TResult> onIamRole,
        Func<TResult> onSsoUser,
        Func<TResult> onIamRoleSession,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IamUser => onIamUser(),
            _ when this == IamRole => onIamRole(),
            _ when this == SsoUser => onSsoUser(),
            _ when this == IamRoleSession => onIamRoleSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onIamUser,
        Action onIamRole,
        Action onSsoUser,
        Action onIamRoleSession,
        Action<string> otherwise)
    {
        if (this == IamUser) onIamUser();
        else if (this == IamRole) onIamRole();
        else if (this == SsoUser) onSsoUser();
        else if (this == IamRoleSession) onIamRoleSession();
        else otherwise(Value);
    }
}
