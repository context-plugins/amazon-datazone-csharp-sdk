using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of single sign-on in Amazon DataZone.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonDataZoneDomainsApi>))]
public sealed class TypeAmazonDataZoneDomainsApi : OpenStringEnum<TypeAmazonDataZoneDomainsApi>
{
    private TypeAmazonDataZoneDomainsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonDataZoneDomainsApi IamIdc = new("IAM_IDC");

    public static readonly TypeAmazonDataZoneDomainsApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onIamIdc, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IamIdc => onIamIdc(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onIamIdc, Action onDisabled, Action<string> otherwise)
    {
        if (this == IamIdc) onIamIdc();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
