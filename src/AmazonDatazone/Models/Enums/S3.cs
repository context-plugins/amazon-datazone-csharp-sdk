using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<S3>))]
public sealed class S3 : OpenStringEnum<S3>
{
    private S3(string value) : base(value)
    {
    }

    public static readonly S3 Read = new("READ");

    public static readonly S3 Write = new("WRITE");

    public TResult Match<TResult>(Func<TResult> onRead, Func<TResult> onWrite, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Read => onRead(),
            _ when this == Write => onWrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onRead, Action onWrite, Action<string> otherwise)
    {
        if (this == Read) onRead();
        else if (this == Write) onWrite();
        else otherwise(Value);
    }
}
