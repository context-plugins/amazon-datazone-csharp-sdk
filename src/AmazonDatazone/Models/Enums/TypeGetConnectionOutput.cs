using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The type of the connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGetConnectionOutput>))]
public sealed class TypeGetConnectionOutput : OpenStringEnum<TypeGetConnectionOutput>
{
    private TypeGetConnectionOutput(string value) : base(value)
    {
    }

    public static readonly TypeGetConnectionOutput Athena = new("ATHENA");

    public static readonly TypeGetConnectionOutput Bigquery = new("BIGQUERY");

    public static readonly TypeGetConnectionOutput Databricks = new("DATABRICKS");

    public static readonly TypeGetConnectionOutput Documentdb = new("DOCUMENTDB");

    public static readonly TypeGetConnectionOutput Dynamodb = new("DYNAMODB");

    public static readonly TypeGetConnectionOutput Hyperpod = new("HYPERPOD");

    public static readonly TypeGetConnectionOutput Iam = new("IAM");

    public static readonly TypeGetConnectionOutput Mysql = new("MYSQL");

    public static readonly TypeGetConnectionOutput Opensearch = new("OPENSEARCH");

    public static readonly TypeGetConnectionOutput Oracle = new("ORACLE");

    public static readonly TypeGetConnectionOutput Postgresql = new("POSTGRESQL");

    public static readonly TypeGetConnectionOutput Redshift = new("REDSHIFT");

    public static readonly TypeGetConnectionOutput S3 = new("S3");

    public static readonly TypeGetConnectionOutput Saphana = new("SAPHANA");

    public static readonly TypeGetConnectionOutput Snowflake = new("SNOWFLAKE");

    public static readonly TypeGetConnectionOutput Spark = new("SPARK");

    public static readonly TypeGetConnectionOutput Sqlserver = new("SQLSERVER");

    public static readonly TypeGetConnectionOutput Teradata = new("TERADATA");

    public static readonly TypeGetConnectionOutput Vertica = new("VERTICA");

    public static readonly TypeGetConnectionOutput WorkflowsMwaa = new("WORKFLOWS_MWAA");

    public static readonly TypeGetConnectionOutput AmazonQ = new("AMAZON_Q");

    public static readonly TypeGetConnectionOutput Mlflow = new("MLFLOW");

    public static readonly TypeGetConnectionOutput Vpc = new("VPC");

    public static readonly TypeGetConnectionOutput Git = new("GIT");

    public static readonly TypeGetConnectionOutput Icebergrestcatalog = new("ICEBERGRESTCATALOG");

    public static readonly TypeGetConnectionOutput Snowflakeicebergrestcatalog = new("SNOWFLAKEICEBERGRESTCATALOG");

    public static readonly TypeGetConnectionOutput Databricksicebergrestcatalog = new("DATABRICKSICEBERGRESTCATALOG");

    public static readonly TypeGetConnectionOutput Workdayicebergrestcatalog = new("WORKDAYICEBERGRESTCATALOG");

    public static readonly TypeGetConnectionOutput Workdayldq = new("WORKDAYLDQ");

    public TResult Match<TResult>(Func<TResult> onAthena,
        Func<TResult> onBigquery,
        Func<TResult> onDatabricks,
        Func<TResult> onDocumentdb,
        Func<TResult> onDynamodb,
        Func<TResult> onHyperpod,
        Func<TResult> onIam,
        Func<TResult> onMysql,
        Func<TResult> onOpensearch,
        Func<TResult> onOracle,
        Func<TResult> onPostgresql,
        Func<TResult> onRedshift,
        Func<TResult> onS3,
        Func<TResult> onSaphana,
        Func<TResult> onSnowflake,
        Func<TResult> onSpark,
        Func<TResult> onSqlserver,
        Func<TResult> onTeradata,
        Func<TResult> onVertica,
        Func<TResult> onWorkflowsMwaa,
        Func<TResult> onAmazonQ,
        Func<TResult> onMlflow,
        Func<TResult> onVpc,
        Func<TResult> onGit,
        Func<TResult> onIcebergrestcatalog,
        Func<TResult> onSnowflakeicebergrestcatalog,
        Func<TResult> onDatabricksicebergrestcatalog,
        Func<TResult> onWorkdayicebergrestcatalog,
        Func<TResult> onWorkdayldq,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Athena => onAthena(),
            _ when this == Bigquery => onBigquery(),
            _ when this == Databricks => onDatabricks(),
            _ when this == Documentdb => onDocumentdb(),
            _ when this == Dynamodb => onDynamodb(),
            _ when this == Hyperpod => onHyperpod(),
            _ when this == Iam => onIam(),
            _ when this == Mysql => onMysql(),
            _ when this == Opensearch => onOpensearch(),
            _ when this == Oracle => onOracle(),
            _ when this == Postgresql => onPostgresql(),
            _ when this == Redshift => onRedshift(),
            _ when this == S3 => onS3(),
            _ when this == Saphana => onSaphana(),
            _ when this == Snowflake => onSnowflake(),
            _ when this == Spark => onSpark(),
            _ when this == Sqlserver => onSqlserver(),
            _ when this == Teradata => onTeradata(),
            _ when this == Vertica => onVertica(),
            _ when this == WorkflowsMwaa => onWorkflowsMwaa(),
            _ when this == AmazonQ => onAmazonQ(),
            _ when this == Mlflow => onMlflow(),
            _ when this == Vpc => onVpc(),
            _ when this == Git => onGit(),
            _ when this == Icebergrestcatalog => onIcebergrestcatalog(),
            _ when this == Snowflakeicebergrestcatalog => onSnowflakeicebergrestcatalog(),
            _ when this == Databricksicebergrestcatalog => onDatabricksicebergrestcatalog(),
            _ when this == Workdayicebergrestcatalog => onWorkdayicebergrestcatalog(),
            _ when this == Workdayldq => onWorkdayldq(),
            _ => otherwise(Value)
        };

    public void Match(Action onAthena,
        Action onBigquery,
        Action onDatabricks,
        Action onDocumentdb,
        Action onDynamodb,
        Action onHyperpod,
        Action onIam,
        Action onMysql,
        Action onOpensearch,
        Action onOracle,
        Action onPostgresql,
        Action onRedshift,
        Action onS3,
        Action onSaphana,
        Action onSnowflake,
        Action onSpark,
        Action onSqlserver,
        Action onTeradata,
        Action onVertica,
        Action onWorkflowsMwaa,
        Action onAmazonQ,
        Action onMlflow,
        Action onVpc,
        Action onGit,
        Action onIcebergrestcatalog,
        Action onSnowflakeicebergrestcatalog,
        Action onDatabricksicebergrestcatalog,
        Action onWorkdayicebergrestcatalog,
        Action onWorkdayldq,
        Action<string> otherwise)
    {
        if (this == Athena) onAthena();
        else if (this == Bigquery) onBigquery();
        else if (this == Databricks) onDatabricks();
        else if (this == Documentdb) onDocumentdb();
        else if (this == Dynamodb) onDynamodb();
        else if (this == Hyperpod) onHyperpod();
        else if (this == Iam) onIam();
        else if (this == Mysql) onMysql();
        else if (this == Opensearch) onOpensearch();
        else if (this == Oracle) onOracle();
        else if (this == Postgresql) onPostgresql();
        else if (this == Redshift) onRedshift();
        else if (this == S3) onS3();
        else if (this == Saphana) onSaphana();
        else if (this == Snowflake) onSnowflake();
        else if (this == Spark) onSpark();
        else if (this == Sqlserver) onSqlserver();
        else if (this == Teradata) onTeradata();
        else if (this == Vertica) onVertica();
        else if (this == WorkflowsMwaa) onWorkflowsMwaa();
        else if (this == AmazonQ) onAmazonQ();
        else if (this == Mlflow) onMlflow();
        else if (this == Vpc) onVpc();
        else if (this == Git) onGit();
        else if (this == Icebergrestcatalog) onIcebergrestcatalog();
        else if (this == Snowflakeicebergrestcatalog) onSnowflakeicebergrestcatalog();
        else if (this == Databricksicebergrestcatalog) onDatabricksicebergrestcatalog();
        else if (this == Workdayicebergrestcatalog) onWorkdayicebergrestcatalog();
        else if (this == Workdayldq) onWorkdayldq();
        else otherwise(Value);
    }
}
