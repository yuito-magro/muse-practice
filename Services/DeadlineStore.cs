using System.Text.Json;
using LifeDeadlineBoard.Models;
using Microsoft.JSInterop;

namespace LifeDeadlineBoard.Services;

public sealed class DeadlineStore(IJSRuntime js)
{
    private const string StorageKey = "life-deadline-board-items-v1";
    private const int MaxImportItems = 1000;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public async Task<List<DeadlineItem>> LoadAsync()
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            var items = JsonSerializer.Deserialize<List<DeadlineItem>>(json) ?? [];
            return NormalizeAll(items);
        }
        catch (JsonException)
        {
            // 保存データが壊れていても、アプリ自体は空の状態で起動できるようにする。
            return [];
        }
    }

    public async Task SaveAsync(IEnumerable<DeadlineItem> items)
    {
        var list = items.ToList();
        foreach (var item in list)
        {
            item.Normalize();
        }

        var json = JsonSerializer.Serialize(list);
        await js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
    }

    /// <summary>今のデータをJSONファイルとしてダウンロードする。</summary>
    public async Task ExportAsync(IEnumerable<DeadlineItem> items)
    {
        var envelope = new ExportEnvelope
        {
            App = "life-deadline-board",
            Version = 1,
            ExportedAt = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz"),
            Items = items.ToList()
        };

        foreach (var item in envelope.Items)
        {
            item.Normalize();
        }

        var json = JsonSerializer.Serialize(envelope, JsonOptions);
        var fileName = $"life-deadline-board-{DateTime.Today:yyyyMMdd}.json";
        await js.InvokeVoidAsync("lifeDeadlineBoard.downloadTextFile", fileName, json);
    }

    /// <summary>
    /// インポート用JSONを読み取る。
    /// エクスポート形式（Items入りオブジェクト）と、旧形式（配列だけ）の両方を受け付ける。
    /// 壊れたJSONや名前のない項目では例外を投げず、結果として返す。
    /// </summary>
    public ImportResult ParseImport(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return ImportResult.Failure("ファイルが空でした。");
        }

        List<DeadlineItem?> rawItems;
        try
        {
            var trimmed = json.TrimStart();
            if (trimmed.StartsWith('['))
            {
                rawItems = JsonSerializer.Deserialize<List<DeadlineItem?>>(json) ?? [];
            }
            else
            {
                var envelope = JsonSerializer.Deserialize<ExportEnvelope>(json);
                if (envelope?.Items is null)
                {
                    return ImportResult.Failure("期限データが見つかりませんでした。エクスポートしたJSONファイルを選んでください。");
                }

                rawItems = envelope.Items.Cast<DeadlineItem?>().ToList();
            }
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return ImportResult.Failure("JSONとして読み取れませんでした。ファイルが壊れていないか確認してください。");
        }

        if (rawItems.Count > MaxImportItems)
        {
            return ImportResult.Failure($"項目が多すぎます（上限{MaxImportItems}件）。");
        }

        var items = new List<DeadlineItem>();
        var skipped = 0;
        foreach (var raw in rawItems)
        {
            if (raw is null || string.IsNullOrWhiteSpace(raw.Title))
            {
                skipped++;
                continue;
            }

            // 入力フォームと同じ範囲に寄せる。範囲外の日付は繰り返し計算で例外になるため取り込まない
            if (raw.DueDate.Year is < 2000 or > 2100)
            {
                skipped++;
                continue;
            }

            raw.Normalize();
            if (raw.Amount is > 100_000_000)
            {
                raw.Amount = null;
            }

            if (raw.Title.Length > 80)
            {
                raw.Title = raw.Title[..80];
            }

            if (raw.Memo.Length > 200)
            {
                raw.Memo = raw.Memo[..200];
            }

            items.Add(raw);
        }

        if (items.Count == 0)
        {
            return ImportResult.Failure("取り込める期限がありませんでした。");
        }

        return new ImportResult(items, skipped, null);
    }

    private static List<DeadlineItem> NormalizeAll(List<DeadlineItem> items)
    {
        var result = new List<DeadlineItem>();
        foreach (var item in items)
        {
            if (item is null)
            {
                continue;
            }

            item.Normalize();
            result.Add(item);
        }

        return result;
    }

    // System.Text.Jsonで読み戻すため、publicなパラメータなしコンストラクタが必要
    public sealed class ExportEnvelope
    {
        public string App { get; set; } = string.Empty;
        public int Version { get; set; }
        public string ExportedAt { get; set; } = string.Empty;
        public List<DeadlineItem> Items { get; set; } = [];
    }

    public sealed record ImportResult(List<DeadlineItem> Items, int Skipped, string? Error)
    {
        public static ImportResult Failure(string error) => new([], 0, error);
    }
}
