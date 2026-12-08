using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The action of the rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAmazonDataZoneOperationsApi>))]
public sealed class ActionAmazonDataZoneOperationsApi : OpenStringEnum<ActionAmazonDataZoneOperationsApi>
{
    private ActionAmazonDataZoneOperationsApi(string value) : base(value)
    {
    }

    public static readonly ActionAmazonDataZoneOperationsApi CreateListingChangeSet = new("CREATE_LISTING_CHANGE_SET");

    public static readonly ActionAmazonDataZoneOperationsApi CreateSubscriptionRequest = new(
        "CREATE_SUBSCRIPTION_REQUEST");

    public TResult Match<TResult>(Func<TResult> onCreateListingChangeSet,
        Func<TResult> onCreateSubscriptionRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateListingChangeSet => onCreateListingChangeSet(),
            _ when this == CreateSubscriptionRequest => onCreateSubscriptionRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateListingChangeSet, Action onCreateSubscriptionRequest, Action<string> otherwise)
    {
        if (this == CreateListingChangeSet) onCreateListingChangeSet();
        else if (this == CreateSubscriptionRequest) onCreateSubscriptionRequest();
        else otherwise(Value);
    }
}
