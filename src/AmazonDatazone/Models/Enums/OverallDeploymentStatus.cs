using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The overall deployment status of the environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverallDeploymentStatus>))]
public sealed class OverallDeploymentStatus : OpenStringEnum<OverallDeploymentStatus>
{
    private OverallDeploymentStatus(string value) : base(value)
    {
    }

    public static readonly OverallDeploymentStatus PendingDeployment = new("PENDING_DEPLOYMENT");

    public static readonly OverallDeploymentStatus InProgress = new("IN_PROGRESS");

    public static readonly OverallDeploymentStatus Successful = new("SUCCESSFUL");

    public static readonly OverallDeploymentStatus FailedValidation = new("FAILED_VALIDATION");

    public static readonly OverallDeploymentStatus FailedDeployment = new("FAILED_DEPLOYMENT");

    public TResult Match<TResult>(Func<TResult> onPendingDeployment,
        Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailedValidation,
        Func<TResult> onFailedDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingDeployment => onPendingDeployment(),
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == FailedValidation => onFailedValidation(),
            _ when this == FailedDeployment => onFailedDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingDeployment,
        Action onInProgress,
        Action onSuccessful,
        Action onFailedValidation,
        Action onFailedDeployment,
        Action<string> otherwise)
    {
        if (this == PendingDeployment) onPendingDeployment();
        else if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == FailedValidation) onFailedValidation();
        else if (this == FailedDeployment) onFailedDeployment();
        else otherwise(Value);
    }
}
