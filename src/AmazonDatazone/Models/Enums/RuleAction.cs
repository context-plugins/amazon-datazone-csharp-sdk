using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RuleAction>))]
public sealed class RuleAction : OpenStringEnum<RuleAction>
{
    private RuleAction(string value) : base(value)
    {
    }

    public static readonly RuleAction CreateListingChangeSet = new("CREATE_LISTING_CHANGE_SET");

    public static readonly RuleAction CreateSubscriptionRequest = new("CREATE_SUBSCRIPTION_REQUEST");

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
