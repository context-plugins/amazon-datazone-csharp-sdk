using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AdditionalAttributesV2DomainsSearchRequest>))]
public sealed class AdditionalAttributesV2DomainsSearchRequest : OpenStringEnum<AdditionalAttributesV2DomainsSearchRequest>
{
    private AdditionalAttributesV2DomainsSearchRequest(string value) : base(value)
    {
    }

    public static readonly AdditionalAttributesV2DomainsSearchRequest Forms = new("FORMS");

    public static readonly AdditionalAttributesV2DomainsSearchRequest TimeSeriesDataPointForms = new(
        "TIME_SERIES_DATA_POINT_FORMS");

    public static readonly AdditionalAttributesV2DomainsSearchRequest TextMatchRationale = new("TEXT_MATCH_RATIONALE");

    public TResult Match<TResult>(Func<TResult> onForms,
        Func<TResult> onTimeSeriesDataPointForms,
        Func<TResult> onTextMatchRationale,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Forms => onForms(),
            _ when this == TimeSeriesDataPointForms => onTimeSeriesDataPointForms(),
            _ when this == TextMatchRationale => onTextMatchRationale(),
            _ => otherwise(Value)
        };

    public void Match(Action onForms,
        Action onTimeSeriesDataPointForms,
        Action onTextMatchRationale,
        Action<string> otherwise)
    {
        if (this == Forms) onForms();
        else if (this == TimeSeriesDataPointForms) onTimeSeriesDataPointForms();
        else if (this == TextMatchRationale) onTextMatchRationale();
        else otherwise(Value);
    }
}
