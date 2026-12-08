using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record CloudFormationProperties
{
    /// <summary>
    /// The template URL of the cloud formation provisioning properties of the environment blueprint.
    /// </summary>
    [JsonPropertyName("templateUrl")]
    public required string TemplateUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
