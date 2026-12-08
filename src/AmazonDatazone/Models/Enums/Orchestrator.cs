using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The orchestrator of the hyper pod properties.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Orchestrator>))]
public sealed class Orchestrator : OpenStringEnum<Orchestrator>
{
    private Orchestrator(string value) : base(value)
    {
    }

    public static readonly Orchestrator Eks = new("EKS");

    public static readonly Orchestrator Slurm = new("SLURM");

    public TResult Match<TResult>(Func<TResult> onEks, Func<TResult> onSlurm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eks => onEks(),
            _ when this == Slurm => onSlurm(),
            _ => otherwise(Value)
        };

    public void Match(Action onEks, Action onSlurm, Action<string> otherwise)
    {
        if (this == Eks) onEks();
        else if (this == Slurm) onSlurm();
        else otherwise(Value);
    }
}
