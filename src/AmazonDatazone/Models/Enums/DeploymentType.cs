using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the last deployment of the environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentType>))]
public sealed class DeploymentType : OpenStringEnum<DeploymentType>
{
    private DeploymentType(string value) : base(value)
    {
    }

    public static readonly DeploymentType Create = new("CREATE");

    public static readonly DeploymentType Update = new("UPDATE");

    public static readonly DeploymentType Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onCreate,
        Func<TResult> onUpdate,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Create => onCreate(),
            _ when this == Update => onUpdate(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreate, Action onUpdate, Action onDelete, Action<string> otherwise)
    {
        if (this == Create) onCreate();
        else if (this == Update) onUpdate();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
