using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleType>))]
public sealed class RuleType : OpenStringEnum<RuleType>
{
    private RuleType(string value) : base(value)
    {
    }

    public static readonly RuleType MetadataFormEnforcement = new("METADATA_FORM_ENFORCEMENT");

    public static readonly RuleType GlossaryTermEnforcement = new("GLOSSARY_TERM_ENFORCEMENT");

    public TResult Match<TResult>(Func<TResult> onMetadataFormEnforcement,
        Func<TResult> onGlossaryTermEnforcement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MetadataFormEnforcement => onMetadataFormEnforcement(),
            _ when this == GlossaryTermEnforcement => onGlossaryTermEnforcement(),
            _ => otherwise(Value)
        };

    public void Match(Action onMetadataFormEnforcement, Action onGlossaryTermEnforcement, Action<string> otherwise)
    {
        if (this == MetadataFormEnforcement) onMetadataFormEnforcement();
        else if (this == GlossaryTermEnforcement) onGlossaryTermEnforcement();
        else otherwise(Value);
    }
}
