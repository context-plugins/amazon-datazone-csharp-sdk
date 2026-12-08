using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNotificationOutput>))]
public sealed class TypeNotificationOutput : OpenStringEnum<TypeNotificationOutput>
{
    private TypeNotificationOutput(string value) : base(value)
    {
    }

    public static readonly TypeNotificationOutput Task = new("TASK");

    public static readonly TypeNotificationOutput Event = new("EVENT");

    public TResult Match<TResult>(Func<TResult> onTask, Func<TResult> onEvent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Task => onTask(),
            _ when this == Event => onEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onTask, Action onEvent, Action<string> otherwise)
    {
        if (this == Task) onTask();
        else if (this == Event) onEvent();
        else otherwise(Value);
    }
}
