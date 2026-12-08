using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListConnections>))]
public sealed class TypeListConnections : OpenStringEnum<TypeListConnections>
{
    private TypeListConnections(string value) : base(value)
    {
    }

    public static readonly TypeListConnections Athena = new("ATHENA");

    public static readonly TypeListConnections Bigquery = new("BIGQUERY");

    public static readonly TypeListConnections Databricks = new("DATABRICKS");

    public static readonly TypeListConnections Documentdb = new("DOCUMENTDB");

    public static readonly TypeListConnections Dynamodb = new("DYNAMODB");

    public static readonly TypeListConnections Hyperpod = new("HYPERPOD");

    public static readonly TypeListConnections Iam = new("IAM");

    public static readonly TypeListConnections Mysql = new("MYSQL");

    public static readonly TypeListConnections Opensearch = new("OPENSEARCH");

    public static readonly TypeListConnections Oracle = new("ORACLE");

    public static readonly TypeListConnections Postgresql = new("POSTGRESQL");

    public static readonly TypeListConnections Redshift = new("REDSHIFT");

    public static readonly TypeListConnections S3 = new("S3");

    public static readonly TypeListConnections Saphana = new("SAPHANA");

    public static readonly TypeListConnections Snowflake = new("SNOWFLAKE");

    public static readonly TypeListConnections Spark = new("SPARK");

    public static readonly TypeListConnections Sqlserver = new("SQLSERVER");

    public static readonly TypeListConnections Teradata = new("TERADATA");

    public static readonly TypeListConnections Vertica = new("VERTICA");

    public static readonly TypeListConnections WorkflowsMwaa = new("WORKFLOWS_MWAA");

    public static readonly TypeListConnections AmazonQ = new("AMAZON_Q");

    public static readonly TypeListConnections Mlflow = new("MLFLOW");

    public static readonly TypeListConnections Vpc = new("VPC");

    public static readonly TypeListConnections Git = new("GIT");

    public static readonly TypeListConnections Icebergrestcatalog = new("ICEBERGRESTCATALOG");

    public static readonly TypeListConnections Snowflakeicebergrestcatalog = new("SNOWFLAKEICEBERGRESTCATALOG");

    public static readonly TypeListConnections Databricksicebergrestcatalog = new("DATABRICKSICEBERGRESTCATALOG");

    public static readonly TypeListConnections Workdayicebergrestcatalog = new("WORKDAYICEBERGRESTCATALOG");

    public static readonly TypeListConnections Workdayldq = new("WORKDAYLDQ");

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
