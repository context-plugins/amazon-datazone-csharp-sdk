using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ValidateForComputeEnvironment>))]
public sealed class ValidateForComputeEnvironment : OpenStringEnum<ValidateForComputeEnvironment>
{
    private ValidateForComputeEnvironment(string value) : base(value)
    {
    }

    public static readonly ValidateForComputeEnvironment Spark = new("SPARK");

    public static readonly ValidateForComputeEnvironment Athena = new("ATHENA");

    public static readonly ValidateForComputeEnvironment Python = new("PYTHON");

    public TResult Match<TResult>(Func<TResult> onSpark,
        Func<TResult> onAthena,
        Func<TResult> onPython,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spark => onSpark(),
            _ when this == Athena => onAthena(),
            _ when this == Python => onPython(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpark, Action onAthena, Action onPython, Action<string> otherwise)
    {
        if (this == Spark) onSpark();
        else if (this == Athena) onAthena();
        else if (this == Python) onPython();
        else otherwise(Value);
    }
}
