using System.Net.Http;
using AmazonDatazone.Api;
using AmazonDatazone.Core;
using AmazonDatazone.Core.Configuration;
using AmazonDatazone.Core.Logging;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon DataZone. 5 operation(s).
/// </summary>
public sealed class AmazonDatazoneClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDatazoneClient(HttpClient httpClient, AmazonDatazoneClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDatazoneClient/2018-05-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-05-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DATAZONE_LOG"),
            "AmazonDatazoneClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccountPools AccountPools => field ??= new AccountPools(_rawClient, _server, _auth);

    public Actions Actions => field ??= new Actions(_rawClient, _server, _auth);

    public AssetTypes AssetTypes => field ??= new AssetTypes(_rawClient, _server, _auth);

    public Assets Assets => field ??= new Assets(_rawClient, _server, _auth);

    public Connections Connections => field ??= new Connections(_rawClient, _server, _auth);

    public DataExportConfiguration DataExportConfiguration =>
        field ??= new DataExportConfiguration(_rawClient, _server, _auth);

    public DataProducts DataProducts => field ??= new DataProducts(_rawClient, _server, _auth);

    public DataSources DataSources => field ??= new DataSources(_rawClient, _server, _auth);

    public Designations Designations => field ??= new Designations(_rawClient, _server, _auth);

    public DomainUnits DomainUnits => field ??= new DomainUnits(_rawClient, _server, _auth);

    public Domains Domains => field ??= new Domains(_rawClient, _server, _auth);

    public EnvironmentBlueprintConfigurations EnvironmentBlueprintConfigurations =>
        field ??= new EnvironmentBlueprintConfigurations(_rawClient, _server, _auth);

    public EnvironmentBlueprints EnvironmentBlueprints =>
        field ??= new EnvironmentBlueprints(_rawClient, _server, _auth);

    public EnvironmentProfiles EnvironmentProfiles => field ??= new EnvironmentProfiles(_rawClient, _server, _auth);

    public Environments Environments => field ??= new Environments(_rawClient, _server, _auth);

    public Filters Filters => field ??= new Filters(_rawClient, _server, _auth);

    public FormTypes FormTypes => field ??= new FormTypes(_rawClient, _server, _auth);

    public Glossaries Glossaries => field ??= new Glossaries(_rawClient, _server, _auth);

    public GlossaryTerms GlossaryTerms => field ??= new GlossaryTerms(_rawClient, _server, _auth);

    public GroupProfiles GroupProfiles => field ??= new GroupProfiles(_rawClient, _server, _auth);

    public Lineage Lineage => field ??= new Lineage(_rawClient, _server, _auth);

    public Listings Listings => field ??= new Listings(_rawClient, _server, _auth);

    public MetadataGenerationRuns MetadataGenerationRuns =>
        field ??= new MetadataGenerationRuns(_rawClient, _server, _auth);

    public NotebookRuns NotebookRuns => field ??= new NotebookRuns(_rawClient, _server, _auth);

    public Notebooks Notebooks => field ??= new Notebooks(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ProjectProfiles ProjectProfiles => field ??= new ProjectProfiles(_rawClient, _server, _auth);

    public Projects Projects => field ??= new Projects(_rawClient, _server, _auth);

    public Revisions Revisions => field ??= new Revisions(_rawClient, _server, _auth);

    public Rules Rules => field ??= new Rules(_rawClient, _server, _auth);

    public Runs Runs => field ??= new Runs(_rawClient, _server, _auth);

    public SubscriptionGrants SubscriptionGrants => field ??= new SubscriptionGrants(_rawClient, _server, _auth);

    public SubscriptionRequests SubscriptionRequests => field ??= new SubscriptionRequests(_rawClient, _server, _auth);

    public SubscriptionTargets SubscriptionTargets => field ??= new SubscriptionTargets(_rawClient, _server, _auth);

    public Subscriptions Subscriptions => field ??= new Subscriptions(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public TimeSeriesDataPoints TimeSeriesDataPoints => field ??= new TimeSeriesDataPoints(_rawClient, _server, _auth);

    public UserProfiles UserProfiles => field ??= new UserProfiles(_rawClient, _server, _auth);
}
