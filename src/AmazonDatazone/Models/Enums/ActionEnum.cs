using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// Specifies whether to publish or unpublish a listing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Publish = new("PUBLISH");

    public static readonly ActionEnum Unpublish = new("UNPUBLISH");

    public TResult Match<TResult>(Func<TResult> onPublish,
        Func<TResult> onUnpublish,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Publish => onPublish(),
            _ when this == Unpublish => onUnpublish(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublish, Action onUnpublish, Action<string> otherwise)
    {
        if (this == Publish) onPublish();
        else if (this == Unpublish) onUnpublish();
        else otherwise(Value);
    }
}
