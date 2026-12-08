using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the trigger source. Valid values are MANUAL, SCHEDULED, and WORKFLOW.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonDataZoneNotebookRunsApi>))]
public sealed class TypeAmazonDataZoneNotebookRunsApi : OpenStringEnum<TypeAmazonDataZoneNotebookRunsApi>
{
    private TypeAmazonDataZoneNotebookRunsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonDataZoneNotebookRunsApi Manual = new("MANUAL");

    public static readonly TypeAmazonDataZoneNotebookRunsApi Scheduled = new("SCHEDULED");

    public static readonly TypeAmazonDataZoneNotebookRunsApi Workflow = new("WORKFLOW");

    public TResult Match<TResult>(Func<TResult> onManual,
        Func<TResult> onScheduled,
        Func<TResult> onWorkflow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manual => onManual(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Workflow => onWorkflow(),
            _ => otherwise(Value)
        };

    public void Match(Action onManual, Action onScheduled, Action onWorkflow, Action<string> otherwise)
    {
        if (this == Manual) onManual();
        else if (this == Scheduled) onScheduled();
        else if (this == Workflow) onWorkflow();
        else otherwise(Value);
    }
}
