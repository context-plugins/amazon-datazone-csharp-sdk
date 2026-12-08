using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The file format for the notebook export. Valid values are PDF and IPYNB.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormatV2DomainsNotebookExportsRequest>))]
public sealed class FileFormatV2DomainsNotebookExportsRequest : OpenStringEnum<FileFormatV2DomainsNotebookExportsRequest>
{
    private FileFormatV2DomainsNotebookExportsRequest(string value) : base(value)
    {
    }

    public static readonly FileFormatV2DomainsNotebookExportsRequest Pdf = new("PDF");

    public static readonly FileFormatV2DomainsNotebookExportsRequest Ipynb = new("IPYNB");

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
