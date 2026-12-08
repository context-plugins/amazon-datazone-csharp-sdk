using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The status of the last deployment of the environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentStatus>))]
public sealed class DeploymentStatus : OpenStringEnum<DeploymentStatus>
{
    private DeploymentStatus(string value) : base(value)
    {
    }

    public static readonly DeploymentStatus InProgress = new("IN_PROGRESS");

    public static readonly DeploymentStatus Successful = new("SUCCESSFUL");

    public static readonly DeploymentStatus Failed = new("FAILED");

    public static readonly DeploymentStatus PendingDeployment = new("PENDING_DEPLOYMENT");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onPendingDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == PendingDeployment => onPendingDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccessful,
        Action onFailed,
        Action onPendingDeployment,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == PendingDeployment) onPendingDeployment();
        else otherwise(Value);
    }
}
