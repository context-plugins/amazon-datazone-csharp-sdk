using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record CustomAccountPoolHandler
{
    /// <summary>
    /// The ARN of the Amazon Web Services Lambda function for the custom Amazon Web Services Lambda handler.
    /// </summary>
    [JsonPropertyName("lambdaFunctionArn")]
    public required string LambdaFunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role that enables Amazon SageMaker Unified Studio to invoke the Amazon Web Services Lambda funtion if the account source is the custom account pool handler.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaExecutionRoleArn")]
    public string? LambdaExecutionRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
