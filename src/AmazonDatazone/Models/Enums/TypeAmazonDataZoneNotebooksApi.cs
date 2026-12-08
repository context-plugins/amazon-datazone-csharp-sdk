using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the notebook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonDataZoneNotebooksApi>))]
public sealed class TypeAmazonDataZoneNotebooksApi : OpenStringEnum<TypeAmazonDataZoneNotebooksApi>
{
    private TypeAmazonDataZoneNotebooksApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonDataZoneNotebooksApi Data = new("DATA");

    public static readonly TypeAmazonDataZoneNotebooksApi Sql = new("SQL");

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
