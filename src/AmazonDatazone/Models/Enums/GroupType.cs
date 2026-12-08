using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The group type for which to search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupType>))]
public sealed class GroupType : OpenStringEnum<GroupType>
{
    private GroupType(string value) : base(value)
    {
    }

    public static readonly GroupType SsoGroup = new("SSO_GROUP");

    public static readonly GroupType DatazoneSsoGroup = new("DATAZONE_SSO_GROUP");

    public static readonly GroupType IamRoleSessionGroup = new("IAM_ROLE_SESSION_GROUP");

    public TResult Match<TResult>(Func<TResult> onSsoGroup,
        Func<TResult> onDatazoneSsoGroup,
        Func<TResult> onIamRoleSessionGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsoGroup => onSsoGroup(),
            _ when this == DatazoneSsoGroup => onDatazoneSsoGroup(),
            _ when this == IamRoleSessionGroup => onIamRoleSessionGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsoGroup,
        Action onDatazoneSsoGroup,
        Action onIamRoleSessionGroup,
        Action<string> otherwise)
    {
        if (this == SsoGroup) onSsoGroup();
        else if (this == DatazoneSsoGroup) onDatazoneSsoGroup();
        else if (this == IamRoleSessionGroup) onIamRoleSessionGroup();
        else otherwise(Value);
    }
}
