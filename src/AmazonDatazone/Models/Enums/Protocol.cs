using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The protocol in the physical endpoints of a connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Protocol>))]
public sealed class Protocol : OpenStringEnum<Protocol>
{
    private Protocol(string value) : base(value)
    {
    }

    public static readonly Protocol Athena = new("ATHENA");

    public static readonly Protocol GlueInteractiveSession = new("GLUE_INTERACTIVE_SESSION");

    public static readonly Protocol Https = new("HTTPS");

    public static readonly Protocol Jdbc = new("JDBC");

    public static readonly Protocol Livy = new("LIVY");

    public static readonly Protocol Odbc = new("ODBC");

    public static readonly Protocol Prism = new("PRISM");

    public TResult Match<TResult>(Func<TResult> onAthena,
        Func<TResult> onGlueInteractiveSession,
        Func<TResult> onHttps,
        Func<TResult> onJdbc,
        Func<TResult> onLivy,
        Func<TResult> onOdbc,
        Func<TResult> onPrism,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Athena => onAthena(),
            _ when this == GlueInteractiveSession => onGlueInteractiveSession(),
            _ when this == Https => onHttps(),
            _ when this == Jdbc => onJdbc(),
            _ when this == Livy => onLivy(),
            _ when this == Odbc => onOdbc(),
            _ when this == Prism => onPrism(),
            _ => otherwise(Value)
        };

    public void Match(Action onAthena,
        Action onGlueInteractiveSession,
        Action onHttps,
        Action onJdbc,
        Action onLivy,
        Action onOdbc,
        Action onPrism,
        Action<string> otherwise)
    {
        if (this == Athena) onAthena();
        else if (this == GlueInteractiveSession) onGlueInteractiveSession();
        else if (this == Https) onHttps();
        else if (this == Jdbc) onJdbc();
        else if (this == Livy) onLivy();
        else if (this == Odbc) onOdbc();
        else if (this == Prism) onPrism();
        else otherwise(Value);
    }
}
