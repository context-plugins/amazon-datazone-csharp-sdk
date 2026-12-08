using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the imported notebook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeStartNotebookImportOutput>))]
public sealed class TypeStartNotebookImportOutput : OpenStringEnum<TypeStartNotebookImportOutput>
{
    private TypeStartNotebookImportOutput(string value) : base(value)
    {
    }

    public static readonly TypeStartNotebookImportOutput Data = new("DATA");

    public static readonly TypeStartNotebookImportOutput Sql = new("SQL");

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
