using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The network access type for the notebook run. Valid values are PUBLIC_INTERNET_ONLY and VPC_ONLY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkAccessType>))]
public sealed class NetworkAccessType : OpenStringEnum<NetworkAccessType>
{
    private NetworkAccessType(string value) : base(value)
    {
    }

    public static readonly NetworkAccessType PublicInternetOnly = new("PUBLIC_INTERNET_ONLY");

    public static readonly NetworkAccessType VpcOnly = new("VPC_ONLY");

    public TResult Match<TResult>(Func<TResult> onPublicInternetOnly,
        Func<TResult> onVpcOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PublicInternetOnly => onPublicInternetOnly(),
            _ when this == VpcOnly => onVpcOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublicInternetOnly, Action onVpcOnly, Action<string> otherwise)
    {
        if (this == PublicInternetOnly) onPublicInternetOnly();
        else if (this == VpcOnly) onVpcOnly();
        else otherwise(Value);
    }
}
