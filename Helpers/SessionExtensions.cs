using System.Text.Json;

namespace SimpleShop.Helpers;

/// <summary>
/// Helper methods to store and retrieve objects (like the Shopping Cart) as JSON in Session.
/// </summary>
public static class SessionExtensions
{
    public static void SetJson<T>(this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }

    public static T? GetJson<T>(this ISession session, string key)
    {
        var data = session.GetString(key);
        return data == null ? default : JsonSerializer.Deserialize<T>(data);
    }
}
