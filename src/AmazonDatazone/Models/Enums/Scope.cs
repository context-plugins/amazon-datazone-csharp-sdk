using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The scope of the connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope Domain = new("DOMAIN");

    public static readonly Scope Project = new("PROJECT");

    public TResult Match<TResult>(Func<TResult> onDomain, Func<TResult> onProject, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Domain => onDomain(),
            _ when this == Project => onProject(),
            _ => otherwise(Value)
        };

    public void Match(Action onDomain, Action onProject, Action<string> otherwise)
    {
        if (this == Domain) onDomain();
        else if (this == Project) onProject();
        else otherwise(Value);
    }
}
