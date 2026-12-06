using System.Text.Json;
using StackExchange.Redis;

namespace EshopClaude.Basket.Api;

// Loads, saves and deletes the single shared basket (JSON string under one fixed key).
// A missing key means an empty basket.
public class BasketStore(IConnectionMultiplexer redis)
{
    private const string Key = "basket:demo";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private IDatabase Db => redis.GetDatabase();

    public async Task<Basket> LoadAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var value = await Db.StringGetAsync(Key);
        if (value.IsNullOrEmpty)
        {
            return Basket.Empty;
        }

        return JsonSerializer.Deserialize<Basket>((string)value!, JsonOptions) ?? Basket.Empty;
    }

    public async Task SaveAsync(Basket basket, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        await Db.StringSetAsync(Key, JsonSerializer.Serialize(basket, JsonOptions));
    }

    public async Task DeleteAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        await Db.KeyDeleteAsync(Key);
    }
}
