using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListNotifications>))]
public sealed class TypeListNotifications : OpenStringEnum<TypeListNotifications>
{
    private TypeListNotifications(string value) : base(value)
    {
    }

    public static readonly TypeListNotifications Task = new("TASK");

    public static readonly TypeListNotifications Event = new("EVENT");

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
