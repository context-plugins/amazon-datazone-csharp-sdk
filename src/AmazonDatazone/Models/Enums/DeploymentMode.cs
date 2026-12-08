using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The deployment mode of the environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentMode>))]
public sealed class DeploymentMode : OpenStringEnum<DeploymentMode>
{
    private DeploymentMode(string value) : base(value)
    {
    }

    public static readonly DeploymentMode OnCreate = new("ON_CREATE");

    public static readonly DeploymentMode OnDemand = new("ON_DEMAND");

    public TResult Match<TResult>(Func<TResult> onOnCreate,
        Func<TResult> onOnDemand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnCreate => onOnCreate(),
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnCreate, Action onOnDemand, Action<string> otherwise)
    {
        if (this == OnCreate) onOnCreate();
        else if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}
