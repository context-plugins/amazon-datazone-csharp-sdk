using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The source of the resource tag of the project.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Project = new("PROJECT");

    public static readonly Source ProjectProfile = new("PROJECT_PROFILE");

    public TResult Match<TResult>(Func<TResult> onProject,
        Func<TResult> onProjectProfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Project => onProject(),
            _ when this == ProjectProfile => onProjectProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onProject, Action onProjectProfile, Action<string> otherwise)
    {
        if (this == Project) onProject();
        else if (this == ProjectProfile) onProjectProfile();
        else otherwise(Value);
    }
}
