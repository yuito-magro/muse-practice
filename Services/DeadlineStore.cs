using System.Text.Json;
using LifeDeadlineBoard.Models;
using Microsoft.JSInterop;

namespace LifeDeadlineBoard.Services;

public sealed class DeadlineStore(IJSRuntime js)
{
    private const string StorageKey = "life-deadline-board-items-v1";

    public async Task<List<DeadlineItem>> LoadAsync()
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<DeadlineItem>>(json) ?? [];
        }
        catch (JsonException)
        {
            // 保存データが壊れていても、アプリ自体は空の状態で起動できるようにする。
            return [];
        }
    }

    public async Task SaveAsync(IEnumerable<DeadlineItem> items)
    {
        var json = JsonSerializer.Serialize(items);
        await js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
    }
}
