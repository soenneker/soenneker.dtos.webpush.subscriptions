using System.Text.Json.Serialization;

namespace Soenneker.Dtos.WebPush.Subscriptions;

/// <summary>Source-generated JSON metadata for a browser push subscription and its keys.</summary>
[JsonSerializable(typeof(WebPushSubscription))]
public partial class WebPushSubscriptionJsonContext : JsonSerializerContext
{
}
