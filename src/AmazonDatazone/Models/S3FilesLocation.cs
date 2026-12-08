using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record S3FilesLocation
{
    /// <summary>
    /// The name of the Amazon Simple Storage Service bucket that contains the files to import.
    /// </summary>
    [JsonPropertyName("bucket")]
    public required string Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The files to import. Cells are created in the order in which you list the files. You can specify between 1 and 100 files.
    /// </summary>
    [JsonPropertyName("fileList")]
    public required IReadOnlyList<S3File> FileList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3FilesLocation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Bucket.ValueEquals(other.Bucket)
            && FileList.ValueEquals(other.FileList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Bucket);
        hash.AddValue(FileList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
