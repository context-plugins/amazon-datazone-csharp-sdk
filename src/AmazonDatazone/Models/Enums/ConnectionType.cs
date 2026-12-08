using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The connection type of the Amazon Web Services Glue connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionType>))]
public sealed class ConnectionType : OpenStringEnum<ConnectionType>
{
    private ConnectionType(string value) : base(value)
    {
    }

    public static readonly ConnectionType Snowflake = new("SNOWFLAKE");

    public static readonly ConnectionType Bigquery = new("BIGQUERY");

    public static readonly ConnectionType Documentdb = new("DOCUMENTDB");

    public static readonly ConnectionType Dynamodb = new("DYNAMODB");

    public static readonly ConnectionType Mysql = new("MYSQL");

    public static readonly ConnectionType Opensearch = new("OPENSEARCH");

    public static readonly ConnectionType Oracle = new("ORACLE");

    public static readonly ConnectionType Postgresql = new("POSTGRESQL");

    public static readonly ConnectionType Redshift = new("REDSHIFT");

    public static readonly ConnectionType Saphana = new("SAPHANA");

    public static readonly ConnectionType Sqlserver = new("SQLSERVER");

    public static readonly ConnectionType Teradata = new("TERADATA");

    public static readonly ConnectionType Vertica = new("VERTICA");

    public static readonly ConnectionType Icebergrestcatalog = new("ICEBERGRESTCATALOG");

    public static readonly ConnectionType Snowflakeicebergrestcatalog = new("SNOWFLAKEICEBERGRESTCATALOG");

    public static readonly ConnectionType Databricksicebergrestcatalog = new("DATABRICKSICEBERGRESTCATALOG");

    public static readonly ConnectionType Workdayicebergrestcatalog = new("WORKDAYICEBERGRESTCATALOG");

    public static readonly ConnectionType Workdayldq = new("WORKDAYLDQ");

    public TResult Match<TResult>(Func<TResult> onSnowflake,
        Func<TResult> onBigquery,
        Func<TResult> onDocumentdb,
        Func<TResult> onDynamodb,
        Func<TResult> onMysql,
        Func<TResult> onOpensearch,
        Func<TResult> onOracle,
        Func<TResult> onPostgresql,
        Func<TResult> onRedshift,
        Func<TResult> onSaphana,
        Func<TResult> onSqlserver,
        Func<TResult> onTeradata,
        Func<TResult> onVertica,
        Func<TResult> onIcebergrestcatalog,
        Func<TResult> onSnowflakeicebergrestcatalog,
        Func<TResult> onDatabricksicebergrestcatalog,
        Func<TResult> onWorkdayicebergrestcatalog,
        Func<TResult> onWorkdayldq,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Snowflake => onSnowflake(),
            _ when this == Bigquery => onBigquery(),
            _ when this == Documentdb => onDocumentdb(),
            _ when this == Dynamodb => onDynamodb(),
            _ when this == Mysql => onMysql(),
            _ when this == Opensearch => onOpensearch(),
            _ when this == Oracle => onOracle(),
            _ when this == Postgresql => onPostgresql(),
            _ when this == Redshift => onRedshift(),
            _ when this == Saphana => onSaphana(),
            _ when this == Sqlserver => onSqlserver(),
            _ when this == Teradata => onTeradata(),
            _ when this == Vertica => onVertica(),
            _ when this == Icebergrestcatalog => onIcebergrestcatalog(),
            _ when this == Snowflakeicebergrestcatalog => onSnowflakeicebergrestcatalog(),
            _ when this == Databricksicebergrestcatalog => onDatabricksicebergrestcatalog(),
            _ when this == Workdayicebergrestcatalog => onWorkdayicebergrestcatalog(),
            _ when this == Workdayldq => onWorkdayldq(),
            _ => otherwise(Value)
        };

    public void Match(Action onSnowflake,
        Action onBigquery,
        Action onDocumentdb,
        Action onDynamodb,
        Action onMysql,
        Action onOpensearch,
        Action onOracle,
        Action onPostgresql,
        Action onRedshift,
        Action onSaphana,
        Action onSqlserver,
        Action onTeradata,
        Action onVertica,
        Action onIcebergrestcatalog,
        Action onSnowflakeicebergrestcatalog,
        Action onDatabricksicebergrestcatalog,
        Action onWorkdayicebergrestcatalog,
        Action onWorkdayldq,
        Action<string> otherwise)
    {
        if (this == Snowflake) onSnowflake();
        else if (this == Bigquery) onBigquery();
        else if (this == Documentdb) onDocumentdb();
        else if (this == Dynamodb) onDynamodb();
        else if (this == Mysql) onMysql();
        else if (this == Opensearch) onOpensearch();
        else if (this == Oracle) onOracle();
        else if (this == Postgresql) onPostgresql();
        else if (this == Redshift) onRedshift();
        else if (this == Saphana) onSaphana();
        else if (this == Sqlserver) onSqlserver();
        else if (this == Teradata) onTeradata();
        else if (this == Vertica) onVertica();
        else if (this == Icebergrestcatalog) onIcebergrestcatalog();
        else if (this == Snowflakeicebergrestcatalog) onSnowflakeicebergrestcatalog();
        else if (this == Databricksicebergrestcatalog) onDatabricksicebergrestcatalog();
        else if (this == Workdayicebergrestcatalog) onWorkdayicebergrestcatalog();
        else if (this == Workdayldq) onWorkdayldq();
        else otherwise(Value);
    }
}
