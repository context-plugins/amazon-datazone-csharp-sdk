using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntityTypeAmazonDataZoneOperationsApi>))]
public sealed class EntityTypeAmazonDataZoneOperationsApi : OpenStringEnum<EntityTypeAmazonDataZoneOperationsApi>
{
    private EntityTypeAmazonDataZoneOperationsApi(string value) : base(value)
    {
    }

    public static readonly EntityTypeAmazonDataZoneOperationsApi DomainUnit = new("DOMAIN_UNIT");

    public TResult Match<TResult>(Func<TResult> onDomainUnit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DomainUnit => onDomainUnit(),
            _ => otherwise(Value)
        };

    public void Match(Action onDomainUnit, Action<string> otherwise)
    {
        if (this == DomainUnit) onDomainUnit();
        else otherwise(Value);
    }
}
