using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListNotebooks>))]
public sealed class TypeListNotebooks : OpenStringEnum<TypeListNotebooks>
{
    private TypeListNotebooks(string value) : base(value)
    {
    }

    public static readonly TypeListNotebooks Data = new("DATA");

    public static readonly TypeListNotebooks Sql = new("SQL");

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
