using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the error message that is returned if the operation cannot be successfully completed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorType>))]
public sealed class ErrorType : OpenStringEnum<ErrorType>
{
    private ErrorType(string value) : base(value)
    {
    }

    public static readonly ErrorType AccessDeniedException = new("ACCESS_DENIED_EXCEPTION");

    public static readonly ErrorType ConflictException = new("CONFLICT_EXCEPTION");

    public static readonly ErrorType InternalServerException = new("INTERNAL_SERVER_EXCEPTION");

    public static readonly ErrorType ResourceNotFoundException = new("RESOURCE_NOT_FOUND_EXCEPTION");

    public static readonly ErrorType ServiceQuotaExceededException = new("SERVICE_QUOTA_EXCEEDED_EXCEPTION");

    public static readonly ErrorType ThrottlingException = new("THROTTLING_EXCEPTION");

    public static readonly ErrorType ValidationException = new("VALIDATION_EXCEPTION");

    public TResult Match<TResult>(Func<TResult> onAccessDeniedException,
        Func<TResult> onConflictException,
        Func<TResult> onInternalServerException,
        Func<TResult> onResourceNotFoundException,
        Func<TResult> onServiceQuotaExceededException,
        Func<TResult> onThrottlingException,
        Func<TResult> onValidationException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDeniedException => onAccessDeniedException(),
            _ when this == ConflictException => onConflictException(),
            _ when this == InternalServerException => onInternalServerException(),
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == ServiceQuotaExceededException => onServiceQuotaExceededException(),
            _ when this == ThrottlingException => onThrottlingException(),
            _ when this == ValidationException => onValidationException(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDeniedException,
        Action onConflictException,
        Action onInternalServerException,
        Action onResourceNotFoundException,
        Action onServiceQuotaExceededException,
        Action onThrottlingException,
        Action onValidationException,
        Action<string> otherwise)
    {
        if (this == AccessDeniedException) onAccessDeniedException();
        else if (this == ConflictException) onConflictException();
        else if (this == InternalServerException) onInternalServerException();
        else if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == ServiceQuotaExceededException) onServiceQuotaExceededException();
        else if (this == ThrottlingException) onThrottlingException();
        else if (this == ValidationException) onValidationException();
        else otherwise(Value);
    }
}
