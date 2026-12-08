using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The file format of the notebook export.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormat>))]
public sealed class FileFormat : OpenStringEnum<FileFormat>
{
    private FileFormat(string value) : base(value)
    {
    }

    public static readonly FileFormat Pdf = new("PDF");

    public static readonly FileFormat Ipynb = new("IPYNB");

    public TResult Match<TResult>(Func<TResult> onPdf, Func<TResult> onIpynb, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ when this == Ipynb => onIpynb(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf, Action onIpynb, Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else if (this == Ipynb) onIpynb();
        else otherwise(Value);
    }
}
