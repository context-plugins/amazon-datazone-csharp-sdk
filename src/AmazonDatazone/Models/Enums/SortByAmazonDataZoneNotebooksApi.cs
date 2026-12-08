using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortByAmazonDataZoneNotebooksApi>))]
public sealed class SortByAmazonDataZoneNotebooksApi : OpenStringEnum<SortByAmazonDataZoneNotebooksApi>
{
    private SortByAmazonDataZoneNotebooksApi(string value) : base(value)
    {
    }

    public static readonly SortByAmazonDataZoneNotebooksApi CreatedAt = new("CREATED_AT");

    public static readonly SortByAmazonDataZoneNotebooksApi UpdatedAt = new("UPDATED_AT");

    public TResult Match<TResult>(Func<TResult> onCreatedAt,
        Func<TResult> onUpdatedAt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatedAt => onCreatedAt(),
            _ when this == UpdatedAt => onUpdatedAt(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatedAt, Action onUpdatedAt, Action<string> otherwise)
    {
        if (this == CreatedAt) onCreatedAt();
        else if (this == UpdatedAt) onUpdatedAt();
        else otherwise(Value);
    }
}
