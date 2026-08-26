using System.Text.Json;

namespace WoodenFishApp.Core.Helpers;

public static class Json
{
    private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        IncludeFields = true,
    };

    public static async Task<T> ToObjectAsync<T>(string value)
    {
        return await Task.Run<T>(() =>
        {
            var res = JsonSerializer.Deserialize<T>(value, options);
            return res;
        });
    }

    public static async Task<string> StringifyAsync(object value)
    {
        return await Task.Run<string>(() =>
        {
            var json = JsonSerializer.Serialize(value, options);
            return json;
        });
    }
}
