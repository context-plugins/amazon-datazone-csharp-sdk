namespace AmazonDatazone.Requests.Domains;

/// <summary>
/// The inputs of the DeleteDomain operation.
/// </summary>
public sealed record DeleteDomainRequest
{
    /// <summary>
    /// The identifier of the Amazon Web Services domain that is to be deleted.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }

    /// <summary>
    /// Specifies whether to skip the check that prevents deletion of a domain that still contains resources. When you use this parameter, Amazon DataZone deletes the domain but might not remove its associated resources, which can leave orphaned resources behind. To delete a domain and fully clean up its associated resources, use cascadeDelete instead. You can't use this parameter together with cascadeDelete.
    /// </summary>
    public bool? SkipDeletionCheck { get; init; }

    /// <summary>
    /// Specifies whether to delete the domain along with all of its associated resources. When you use this parameter, Amazon DataZone deletes the domain and cleanly removes its associated resources without leaving orphaned resources behind. Amazon DataZone reports deletion progress in the deleteProgress field. Amazon DataZone reports any resources that it can't delete in the failureReasons field of the GetDomain response. You can't use this parameter together with skipDeletionCheck. If you don't specify a value, the default is false.
    /// </summary>
    public bool? CascadeDelete { get; init; }
}
