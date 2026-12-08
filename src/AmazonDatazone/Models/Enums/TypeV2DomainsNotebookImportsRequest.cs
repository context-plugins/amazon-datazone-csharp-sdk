using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the notebook to import. If not specified, defaults to DATA.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeV2DomainsNotebookImportsRequest>))]
public sealed class TypeV2DomainsNotebookImportsRequest : OpenStringEnum<TypeV2DomainsNotebookImportsRequest>
{
    private TypeV2DomainsNotebookImportsRequest(string value) : base(value)
    {
    }

    public static readonly TypeV2DomainsNotebookImportsRequest Data = new("DATA");

    public static readonly TypeV2DomainsNotebookImportsRequest Sql = new("SQL");

    public TResult Match<TResult>(Func<TResult> onData, Func<TResult> onSql, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Data => onData(),
            _ when this == Sql => onSql(),
            _ => otherwise(Value)
        };

    public void Match(Action onData, Action onSql, Action<string> otherwise)
    {
        if (this == Data) onData();
        else if (this == Sql) onSql();
        else otherwise(Value);
    }
}
