using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record UsernamePassword
{
    /// <summary>
    /// The password of a connection.
    /// </summary>
    [JsonPropertyName("password")]
    public required string Password
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The username of a connection.
    /// </summary>
    [JsonPropertyName("username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
