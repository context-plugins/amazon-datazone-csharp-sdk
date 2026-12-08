using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RuleTypeListRules>))]
public sealed class RuleTypeListRules : OpenStringEnum<RuleTypeListRules>
{
    private RuleTypeListRules(string value) : base(value)
    {
    }

    public static readonly RuleTypeListRules MetadataFormEnforcement = new("METADATA_FORM_ENFORCEMENT");

    public static readonly RuleTypeListRules GlossaryTermEnforcement = new("GLOSSARY_TERM_ENFORCEMENT");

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
