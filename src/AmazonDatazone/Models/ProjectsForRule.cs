using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record ProjectsForRule
{
    /// <summary>
    /// The selection mode of the rule.
    /// </summary>
    [JsonPropertyName("selectionMode")]
    public required SelectionModeProjectsForRule SelectionMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specific projects in which the rule is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("specificProjects")]
    public IReadOnlyList<string>? SpecificProjects { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProjectsForRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SelectionMode.ValueEquals(other.SelectionMode)
            && SpecificProjects.ValueEquals(other.SpecificProjects)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SelectionMode);
        hash.AddValue(SpecificProjects);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
