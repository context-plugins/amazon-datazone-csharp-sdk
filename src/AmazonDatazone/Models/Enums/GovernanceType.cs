using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The governance type of the Spark EMR.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GovernanceType>))]
public sealed class GovernanceType : OpenStringEnum<GovernanceType>
{
    private GovernanceType(string value) : base(value)
    {
    }

    public static readonly GovernanceType AwsManaged = new("AWS_MANAGED");

    public static readonly GovernanceType UserManaged = new("USER_MANAGED");

    public TResult Match<TResult>(Func<TResult> onAwsManaged,
        Func<TResult> onUserManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsManaged => onAwsManaged(),
            _ when this == UserManaged => onUserManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsManaged, Action onUserManaged, Action<string> otherwise)
    {
        if (this == AwsManaged) onAwsManaged();
        else if (this == UserManaged) onUserManaged();
        else otherwise(Value);
    }
}
